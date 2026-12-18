using System.Text.Json;

namespace MiniERP.Storage;

public static class JsonStorage
    {
        public static void Salvar<T>(string caminho, List<T> dados)
        {
            try
            {
                string? pasta = Path.GetDirectoryName(caminho);
                if (!string.IsNullOrEmpty(pasta))
                {
                    Directory.CreateDirectory(pasta);
                }

                var opcoes = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(dados, opcoes);
                File.WriteAllText(caminho, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao salvar arquivo: {ex.Message}");
            }
        }

        public static List<T> Carregar<T>(string caminho)
        {
            try
            {
                if (!File.Exists(caminho))
                {
                    return new List<T>();
                }

                string json = File.ReadAllText(caminho);
                return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao ler arquivo: {ex.Message}");
                return new List<T>();
            }
        }
    }

