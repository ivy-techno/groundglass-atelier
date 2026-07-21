using System;
using System.Collections.Generic;
using GroundglassAtelier.Core.Domain.Geometry;

namespace GroundglassAtelier.Core.Domain.Murals
{
    [Serializable]
    public struct MuralSectionCoordinate : IEquatable<MuralSectionCoordinate>
    {
        public readonly int Column;
        public readonly int Row;

        public MuralSectionCoordinate(int column, int row)
        {
            if (column < 0 || row < 0) throw new ArgumentOutOfRangeException("Mural coordinates cannot be negative.");
            Column = column;
            Row = row;
        }

        public string Label
        {
            get
            {
                var column = Column;
                var letters = string.Empty;
                do
                {
                    letters = (char)('A' + (column % 26)) + letters;
                    column = (column / 26) - 1;
                } while (column >= 0);
                return letters + (Row + 1).ToString();
            }
        }

        public bool Equals(MuralSectionCoordinate other) { return Column == other.Column && Row == other.Row; }
        public override bool Equals(object obj) { return obj is MuralSectionCoordinate && Equals((MuralSectionCoordinate)obj); }
        public override int GetHashCode() { unchecked { return (Column * 397) ^ Row; } }
        public override string ToString() { return Label; }
    }

    [Serializable]
    public sealed class MuralPlan
    {
        private readonly Vec2[] _registerMarks;

        public MuralPlan(
            string cartoonAssetId,
            double widthMeters,
            double heightMeters,
            int columns,
            int rows,
            Vec2[] registerMarks)
        {
            Numeric.RequireFinite(widthMeters, "widthMeters");
            Numeric.RequireFinite(heightMeters, "heightMeters");
            if (widthMeters <= 0d || heightMeters <= 0d) throw new ArgumentOutOfRangeException("Mural dimensions must be positive.");
            if (columns <= 0 || rows <= 0) throw new ArgumentOutOfRangeException("A mural grid must have at least one row and column.");
            CartoonAssetId = cartoonAssetId ?? string.Empty;
            WidthMeters = widthMeters;
            HeightMeters = heightMeters;
            Columns = columns;
            Rows = rows;
            _registerMarks = registerMarks == null ? new Vec2[0] : (Vec2[])registerMarks.Clone();
        }

        public string CartoonAssetId { get; private set; }
        public double WidthMeters { get; private set; }
        public double HeightMeters { get; private set; }
        public int Columns { get; private set; }
        public int Rows { get; private set; }
        public IReadOnlyList<Vec2> RegisterMarks { get { return _registerMarks; } }

        public Rect2 Bounds { get { return new Rect2(0d, 0d, WidthMeters, HeightMeters); } }

        public Rect2 GetSectionBounds(MuralSectionCoordinate section)
        {
            if (section.Column >= Columns || section.Row >= Rows) throw new ArgumentOutOfRangeException("section");
            var width = WidthMeters / Columns;
            var height = HeightMeters / Rows;
            return new Rect2(section.Column * width, section.Row * height, width, height);
        }

        public bool TryGetSectionAt(Vec2 groundPoint, out MuralSectionCoordinate section)
        {
            if (!Bounds.Contains(groundPoint))
            {
                section = new MuralSectionCoordinate(0, 0);
                return false;
            }
            var column = Math.Min(Columns - 1, (int)Math.Floor((groundPoint.X / WidthMeters) * Columns));
            var row = Math.Min(Rows - 1, (int)Math.Floor((groundPoint.Y / HeightMeters) * Rows));
            section = new MuralSectionCoordinate(column, row);
            return true;
        }

        public Vec2 GroundToSectionLocal(Vec2 groundPoint, MuralSectionCoordinate section)
        {
            var bounds = GetSectionBounds(section);
            return new Vec2((groundPoint.X - bounds.X) / bounds.Width, (groundPoint.Y - bounds.Y) / bounds.Height);
        }
    }
}
