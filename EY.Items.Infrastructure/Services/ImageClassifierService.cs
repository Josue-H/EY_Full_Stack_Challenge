using EY.Items.Application.Interfaces;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace EY.Items.Infrastructure.Services
{
    public class ImageClassifierService : IImageClassifierService
    {
        private readonly MLContext _mlContext;
        private readonly ITransformer _model;
        private readonly string[] _labels;

        public ImageClassifierService(string modelPath)
        {
            _mlContext = new MLContext();
            _labels = File.ReadAllLines("Models/imagenet_labels.txt");


            var pipeline = _mlContext.Transforms
                .LoadImages(outputColumnName: "input_image", imageFolder: "", inputColumnName: nameof(ImageInput.ImagePath))
                .Append(_mlContext.Transforms.ResizeImages(
                    outputColumnName: "input_resized",
                    imageWidth: 224,
                    imageHeight: 224,
                    inputColumnName: "input_image"))
                .Append(_mlContext.Transforms.ExtractPixels(
                    outputColumnName: "image_tensor",
                    inputColumnName: "input_resized",
                    interleavePixelColors: true,
                    scaleImage: 1f / 255f))
                .Append(_mlContext.Transforms.ApplyOnnxModel(
                    outputColumnName: "output_0",
                    inputColumnName: "image_tensor",
                    modelFile: modelPath));




            var emptyData = _mlContext.Data.LoadFromEnumerable(new List<ImageInput>());
            _model = pipeline.Fit(emptyData);
        }

        public Task<(string Categoria, float Confianza)> ClassifyImageAsync(string imagePath)
        {
            var data = new List<ImageInput> { new ImageInput { ImagePath = imagePath } };
            var dataView = _mlContext.Data.LoadFromEnumerable(data);

            var predictions = _model.Transform(dataView);
            var scores = predictions.GetColumn<float[]>("output_0").First();

            var exp = scores.Select(MathF.Exp).ToArray();
            var sumExp = exp.Sum();
            var probs = exp.Select(v => v / sumExp).ToArray();

            var maxIndex = Array.IndexOf(probs, probs.Max());
            var confidence = probs[maxIndex];

            var label = _labels.Length > maxIndex ? _labels[maxIndex] : $"Clase {maxIndex}";

            return Task.FromResult((label, confidence));
        }

    }

    public class ImageInput
    {
        public string ImagePath { get; set; } = string.Empty;
    }
}
