namespace Shapes
{ 
    public class MyRectangle : IFigure, IComparable<MyRectangle>, ICloneable
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public MyRectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        // Площадь прямоугольника
        public double GetArea()
        {
          return  Width* Height;
        }

        // Периметр прямоугольника
        public double GetPerimeter()
        {
           return 2 * (Width + Height);
        }

        // Информация о фигуре
        public string GetInfo()
        {
            return $"Прямоугольник: ширина = {Width}, высота = {Height}, " +
                   $"площадь = {GetArea():F2}, периметр = {GetPerimeter():F2}";
        }

        // Сравнение по площади
        public int CompareTo(MyRectangle other)
        {
            if (other == null) return 1;
            return this.GetArea().CompareTo(other.GetArea());
        }

        // Клонирование объекта
        public object Clone()
        {
            return new MyRectangle(this.Width, this.Height);
        }
    }

    /// <summary>
    /// Класс "Круг" реализует интерфейсы IFigure, IComparable, ICloneable.
    /// </summary>
    public class Circle : IFigure, IComparable<Circle>, ICloneable
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        // Площадь круга
        public double GetArea()
        {
            return Math.PI * Math.Pow(Radius, 2);
        }

        // Периметр (длина окружности)
        public double GetPerimeter()
        {
            return 2 * Math.PI * Radius;
        }

        // Информация о фигуре
        public string GetInfo()
        {
            return $"Круг: радиус = {Radius}, площадь = {GetArea():F2}, длина окружности = {GetPerimeter():F2}";
        }

        // Сравнение по площади
        public int CompareTo(Circle other)
        {
            if (other == null) return 1;
            return this.GetArea().CompareTo(other.GetArea());
        }

        // Клонирование объекта
        public object Clone()
        {
            return new Circle(this.Radius);
        }
    }
}
