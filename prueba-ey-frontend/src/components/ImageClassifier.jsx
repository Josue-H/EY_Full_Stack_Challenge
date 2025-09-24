import { useState } from "react";
import { classifyImage } from "../services/classifierService";

function ImageClassifier() {
  const [file, setFile] = useState(null);
  const [preview, setPreview] = useState(null);
  const [result, setResult] = useState(null);
  const [loading, setLoading] = useState(false);

  const handleFileChange = (e) => {
    const selected = e.target.files[0];
    setFile(selected);
    if (selected) {
      setPreview(URL.createObjectURL(selected));
      setResult(null);
    }
  };

  const handleClassify = async () => {
    if (!file) return;
    setLoading(true);
    try {
      const response = await classifyImage(file);
      setResult(response);
    } catch (error) {
      console.error(error);
      setResult({ categoria: "Error", confianza: 0 });
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="container my-4">
      <div className="card shadow">
        <div className="card-body text-center">
          <h2 className="mb-3">Clasificar Imagen</h2>

          <input
            type="file"
            accept="image/*"
            onChange={handleFileChange}
            className="form-control mb-3"
          />

          {preview && (
            <div className="mb-3">
              <img
                src={preview}
                alt="preview"
                className="img-thumbnail"
                style={{ maxWidth: "250px" }}
              />
            </div>
          )}

          <button
            onClick={handleClassify}
            className="btn btn-primary"
            disabled={!file || loading}
          >
            {loading ? "Clasificando..." : "Clasificar"}
          </button>

          {result && (
            <div className="mt-4">
              <h5>Resultado:</h5>
              <p>
                <strong>Categoría:</strong> {result.categoria} <br />
                <strong>Confianza:</strong>{" "}
                {(result.confianza * 100).toFixed(2)}%
              </p>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}

export default ImageClassifier;
