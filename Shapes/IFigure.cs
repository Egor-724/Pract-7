using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shapes
{
    public interface IFigure
    {
        double GetArea();     // Метод для вычисления площади
        double GetPerimeter(); // Метод для вычисления периметра
        string GetInfo();     // Метод для вывода информации о фигуре
    }

}
