namespace Z1.Model.APIs
{
    public class FeriadoDTO
    {
        public Guid? Id { get; set; }

        public string? Data { get; set; }

        public string? Nome { get; set; }

        public string? Tipo { get; set; }

        public string? Descricao { get; set; }

        public string? Uf { get; set; }

        public int? CodigoIbge { get; set; }

        public bool Bancario { get; set; }
    }

    public class FeriadosNacionaisResponseDTO
    {
        public string? Tipo { get; set; }

        public string? Ano { get; set; }

        public List<FeriadoDTO> Feriados { get; set; } = [];

        //public MetaDTO? Meta { get; set; }
    }

    public class FeriadosEstaduaisResponseDTO
    {
        public string? Uf { get; set; }

        public string? Ano { get; set; }

        public List<FeriadoDTO> Feriados { get; set; } = [];

        //public MetaDTO? Meta { get; set; }
    }

    public class MunicipioDTO
    {
        public string? Ibge { get; set; }

        public string? Nome { get; set; }

        public string? Uf { get; set; }
    }
}
