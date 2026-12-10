using Autofac;
using Mapster;
using MapsterMapper;
using ClimaAPI.Application;
using ClimaAPI.Application.Interfaces;
using ClimaAPI.Application.Mappers;
using ClimaAPI.Domain.Interfaces.Repositories;
using ClimaAPI.Domain.Interfaces.Services;
using ClimaAPI.Domain.Services;
using ClimaAPI.Infrastructure.Data.Repositories;

namespace ClimaAPI.Infrastructure.CrossCutting.IOC
{
    public class ConfigurationIoc
    {
        public static void Load(ContainerBuilder builder)
        {
            builder.RegisterType<ApplicationServiceRegistro>().As<IApplicationServiceRegistro>();
            builder.RegisterType<ServiceCidade>().As<IServiceCidade>();
            builder.RegisterType<ServiceRegistro>().As<IServiceRegistro>();
            builder.RegisterType<RepositoryCidade>().As<IRepositoryCidade>();
            builder.RegisterType<RepositoryRegistro>().As<IRepositoryRegistro>();
            builder.Register(ctx => {
                var cfg = new TypeAdapterConfig();
                cfg.Apply(new DtoToModelMappingCidade());
                cfg.Apply(new ModelToDtoMappingCidade());
                cfg.Apply(new DtoToModelMappingRegistro());
                cfg.Apply(new ModelToDtoMappingRegistro());
                cfg.Apply(new OpenWeatherToRegistroDto());
                cfg.Apply(new OpenWeatherToRegistro());
                cfg.Apply(new OpenWeatherToCidade());
                return cfg;
            }).SingleInstance();

            builder.Register(ctx => new Mapper(ctx.Resolve<TypeAdapterConfig>())).As<IMapper>().InstancePerLifetimeScope();
        }
    }

}
