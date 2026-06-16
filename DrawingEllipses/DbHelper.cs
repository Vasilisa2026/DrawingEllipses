using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;

namespace DrawingEllipses
{
    public static class DbHelper
    {
        private static string connString = "Host=localhost;Username=postgres;Password=postgres;Database=Ellipse";

        public static async Task CreateDbStructureAsync()
        {
            var query = "CREATE TABLE IF NOT EXISTS ellipses (" +
                        "id SERIAL PRIMARY KEY, " +
                        "x double precision NOT NULL, " +
                        "y double precision NOT NULL, " +
                        "width double precision NOT NULL, " +
                        "height double precision NOT NULL, " +
                        "color varchar(7) NOT NULL)";

            await using var conn = new NpgsqlConnection(connString);
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(query, conn);
            await cmd.ExecuteNonQueryAsync();
        }

        public static async Task SaveEllipseAsync(Ellipse ellipse)
        {
            var color = ((SolidColorBrush)ellipse.Fill).Color;
            var colorHex = $"#{color.R:X2}{color.G:X2}{color.B:X2}";

            var query = "INSERT INTO ellipses (x, y, width, height, color) VALUES (@x, @y, @width, @height, @color)";
            await using var conn = new NpgsqlConnection(connString);
            await conn.OpenAsync();
            await using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@x", ellipse.X);
            cmd.Parameters.AddWithValue("@y", ellipse.Y);
            cmd.Parameters.AddWithValue("@width", ellipse.Width);
            cmd.Parameters.AddWithValue("@height", ellipse.Height);
            cmd.Parameters.AddWithValue("@color", colorHex);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
