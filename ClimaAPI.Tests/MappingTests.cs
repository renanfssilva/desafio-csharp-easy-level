using System;
using ClimaAPI.Application.Dtos;
using ClimaAPI.Application.Mappers;
using ClimaAPI.Domain.Entities;
using Mapster;
using MapsterMapper;
using Xunit;

namespace ClimaAPI.Tests
{
    public class MappingTests
    {
        private readonly IMapper _mapper;
        private readonly OpenWeatherResposta _resposta = new OpenWeatherResposta
        {
            Id = 3448439,
            Name = "São Paulo",
            Main = new Main { Temp = 23.5 },
            Coord = new Coord { Lat = -23.55, Lon = -46.63 }
        };

        public MappingTests()
        {
            var config = new TypeAdapterConfig();
            config.Scan(typeof(OpenWeatherToCidade).Assembly);
            _mapper = new Mapper(config);
        }

        [Fact]
        public void ShouldMapOpenWeatherResponseToCidade()
        {
            var cidade = _mapper.Map<Cidade>(_resposta);

            Assert.Equal(3448439, cidade.CidadeId);
            Assert.Equal("São Paulo", cidade.Nome);
            Assert.Equal(-23.55, cidade.Latitude);
            Assert.Equal(-46.63, cidade.Longitude);
        }

        [Fact]
        public void ShouldMapOpenWeatherResponseToRegistro()
        {
            var registro = _mapper.Map<Registro>(_resposta);

            Assert.Equal(0, registro.RegistroId);
            Assert.Equal(3448439, registro.CidadeId);
            Assert.Equal(23.5, registro.Temperatura);
            Assert.True((DateTime.Now - registro.Data).TotalMinutes < 1);
        }

        [Fact]
        public void ShouldMapOpenWeatherResponseToRegistroDto()
        {
            var dto = _mapper.Map<RegistroDto>(_resposta);

            Assert.Equal("São Paulo", dto.CidadeNome);
            Assert.Equal(23.5, dto.Temperatura);
            Assert.True((DateTime.Now - dto.Data).TotalMinutes < 1);
        }

        [Fact]
        public void ShouldMapRegistroToRegistroDto()
        {
            var data = new DateTime(2021, 3, 22);
            var dto = _mapper.Map<RegistroDto>(new Registro { RegistroId = 1, CidadeId = 3448439, Temperatura = 20.1, Data = data });

            Assert.Equal(20.1, dto.Temperatura);
            Assert.Equal(data, dto.Data);
        }
    }
}
