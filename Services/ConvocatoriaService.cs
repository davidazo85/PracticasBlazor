using Npgsql;

namespace Blazor.Services
{
    public record ConvocatoriaDto(int Id, int Anyo, string Nombre);
    public class ConvocatoriaService
    {
        private readonly NpgsqlDataSource _dataSource;

        public ConvocatoriaService(NpgsqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        public async Task<List<ConvocatoriaDto>> GetConvocatoriasAsync()
        {
            var convocatorias = new List<ConvocatoriaDto>();

            using (var connection = await _dataSource.OpenConnectionAsync())
            {
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT id, anyo, nombre FROM convocatoria";

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var convocatoria = new ConvocatoriaDto(
                                reader.GetInt32(0),
                                reader.GetInt32(1),
                                reader.GetString(2)
                            );
                            convocatorias.Add(convocatoria);
                        }
                    }
                }
            }

            return convocatorias;
        }

    }
}