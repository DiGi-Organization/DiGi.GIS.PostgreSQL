using NetTopologySuite.Geometries;
using NetTopologySuite.Operation.Overlay;
using NetTopologySuite.Operation.OverlayNG;
using System;
using System.Collections.Generic;

namespace DiGi.GIS.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Splits a footprint over the cells of a regular grid with its origin at (0, 0): the area of the footprint inside every cell it reaches (DiGi.GIS.PostgreSQL#128).
        /// <para>A footprint crossing a cell boundary is divided between the cells, so the areas sum to the footprint's own area and nothing is counted twice. Cell (<c>x</c>, <c>y</c>) spans <c>[x·size, (x+1)·size] × [y·size, (y+1)·size]</c>.</para>
        /// </summary>
        /// <param name="geometry">The footprint in a metric projected system (EPSG:2180).</param>
        /// <param name="cellSize">The cell size in metres; must be positive.</param>
        /// <returns>The cells the footprint has a positive area in, or null when the geometry is null or empty or the cell size is not positive.</returns>
        public static List<(int CellX, int CellY, double Area)>? GridCellAreas(this NetTopologySuite.Geometries.Geometry? geometry, int cellSize)
        {
            if (geometry is null || geometry.IsEmpty || cellSize <= 0)
            {
                return null;
            }

            Envelope envelope = geometry.EnvelopeInternal;

            int x_Min = (int)Math.Floor(envelope.MinX / cellSize);
            int x_Max = (int)Math.Floor(envelope.MaxX / cellSize);
            int y_Min = (int)Math.Floor(envelope.MinY / cellSize);
            int y_Max = (int)Math.Floor(envelope.MaxY / cellSize);

            // Most footprints are far smaller than a cell and lie inside one: no overlay is needed for them.
            if (x_Min == x_Max && y_Min == y_Max)
            {
                return [(x_Min, y_Min, geometry.Area)];
            }

            List<(int CellX, int CellY, double Area)> result = [];
            for (int x = x_Min; x <= x_Max; x++)
            {
                for (int y = y_Min; y <= y_Max; y++)
                {
                    NetTopologySuite.Geometries.Geometry geometry_Cell = geometry.Factory.ToGeometry(new Envelope(x * (double)cellSize, (x + 1) * (double)cellSize, y * (double)cellSize, (y + 1) * (double)cellSize));

                    double area = OverlayNGRobust.Overlay(geometry, geometry_Cell, SpatialFunction.Intersection).Area;
                    if (area > Core.Constants.Tolerance.Distance)
                    {
                        result.Add((x, y, area));
                    }
                }
            }

            return result;
        }
    }
}
