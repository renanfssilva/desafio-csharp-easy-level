using Mapster;
using ClimaAPI.Application.Dtos;
using ClimaAPI.Domain.Entities;

namespace ClimaAPI.Application.Mappers
{
    public class DtoToModelMappingRegistro : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            RegistroMap(config);
        }

        private static void RegistroMap(TypeAdapterConfig config)
        {
            config.NewConfig<RegistroDto, Registro>()
                .Ignore(dest => dest.RegistroId)
                .Map(dest => dest.Data, src => src.Data)
                .Map(dest => dest.Temperatura, src => src.Temperatura)
                .Map(dest => dest.CidadeId, src => new Cidade
                {
                    Nome = src.CidadeNome
                });
        }
    }
}
