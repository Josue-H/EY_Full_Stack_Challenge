using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EY.Items.Application.Interfaces
{
    public interface IImageClassifierService
    {
        Task<(string Categoria, float Confianza)> ClassifyImageAsync(string imagePath);
    }
}
