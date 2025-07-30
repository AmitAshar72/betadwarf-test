// Refactored to follow the Single Responsibility Principle (SRP):
// - Rectangle and Circle now only store geometric data.
// - Rendering logic is separated into IShapeRenderer and its implementations.
// - ShapeRendererFactory creates appropriate renderers for each shape.

namespace Exercises.SingleResponsabilityPrinciple
{
	using System;
	using Exercises.Dependencies;

	// Geometric data class: only stores rectangle properties
	public class Rectangle
    {
        public float CenterX { get; set; }
        public float CenterY { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
    }

    // Geometric data class: only stores circle properties
    public class Circle
    {
        public float CenterX { get; set; }
        public float CenterY { get; set; }
        public float Radius { get; set; }
    }

	// Rendering interface: contract for drawing shapes
	public interface IShapeRenderer
	{
		void Draw(Canvas canvas);
	}

	// Handles rendering of Rectangle objects
	public class RectangleRenderer : IShapeRenderer
	{
		private readonly Rectangle _rectangle;

		public RectangleRenderer(Rectangle rectangle)
		{
			_rectangle = rectangle ?? throw new ArgumentNullException(nameof(rectangle));
		}

		public void Draw(Canvas canvas)
		{
			var halfWidth = _rectangle.Width * 0.5f;
			var halfHeight = _rectangle.Height * 0.5f;

			var left = _rectangle.CenterX - halfWidth;
			var right = _rectangle.CenterX + halfWidth;
			var top = _rectangle.CenterY + halfHeight;
			var bot = _rectangle.CenterY - halfHeight;

			canvas.DrawLine(left, top, right, top);
			canvas.DrawLine(right, top, right, bot);
			canvas.DrawLine(right, bot, left, bot);
			canvas.DrawLine(left, bot, left, top);
		}
	}

	// Handles rendering of Circle objects
	public class CircleRenderer : IShapeRenderer
	{
		private readonly Circle _circle;

		public CircleRenderer(Circle circle)
		{
			_circle = circle ?? throw new ArgumentNullException(nameof(circle));
		}

		public void Draw(Canvas canvas)
		{
			const float step = (float)Math.PI * 2 * 0.02f;

			var startX = 0.0f;
			var startY = 0.0f;
			for (var i = 0.0f; i <= (float)Math.PI * 2 + step * 0.5f; i += step)
			{
				var stopX = (float)Math.Cos(i * _circle.Radius);
				var stopY = (float)Math.Sin(i * _circle.Radius);

				canvas.DrawLine(startX, startY, stopX, stopY);

				startX = stopX;
				startY = stopY;
			}
		}
	}

	// Factory for creating appropriate shape renderers
	public static class ShapeRendererFactory
	{
		public static IShapeRenderer CreateRenderer(Rectangle rectangle)
		{
			return new RectangleRenderer(rectangle);
		}

		public static IShapeRenderer CreateRenderer(Circle circle)
		{
			return new CircleRenderer(circle);
		}
	}

    // Example usage: draws 10 rectangles and circles, vertically aligned
    public class E1
    {
        public static void Init(Canvas surface)
        {
            var posX = 0.0f;
            var posY = 0.0f;
            for (var i = 0; i < 10; ++i)
            {
                var rect = new Rectangle() { CenterX = posX, CenterY = posY, Width = 50, Height = 50 };
                var circle = new Circle() { CenterX = posX, CenterY = posY, Radius = 50 };
                
                // Use factory to get renderers for each shape
                var rectRenderer = ShapeRendererFactory.CreateRenderer(rect);
                var circleRenderer = ShapeRendererFactory.CreateRenderer(circle);
                
                rectRenderer.Draw(surface);
                circleRenderer.Draw(surface);

                posY += 50;
            }
        }
    }
}
