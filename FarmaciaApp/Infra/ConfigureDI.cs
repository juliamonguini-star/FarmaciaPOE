using FarmaciaDomain;
using FarmaciaRepository.Base;
using FarmaciaRepository.Context;
using FarmaciaService.Base;
using FarmaciaService.Validator;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FarmaciaApp.Infra
{
    public static class ConfigureDI
    {
        public static IServiceProvider? ServiceProvider;

        public static void Configure()
        {
            var services = new ServiceCollection();
            var conexao = File.ReadAllText("Config/ConfigDB.txt");

            services.AddDbContext<MyDBContext>(
                o => o.UseNpgsql(conexao), ServiceLifetime.Transient);

            // Fornecedor
            services.AddTransient<IBaseRepository<Fornecedor>, BaseRepository<Fornecedor>>();
            services.AddTransient<IValidator<Fornecedor>, FornecedorValidator>();
            services.AddTransient<IBaseService<Fornecedor>, BaseService<Fornecedor>>();
            services.AddTransient<Cadastro.CadastroFornecedo>();

            // Categoria
            services.AddTransient<IBaseRepository<Categoria>, BaseRepository<Categoria>>();
            services.AddTransient<IValidator<Categoria>, CategoriaValidator>();
            services.AddTransient<IBaseService<Categoria>, BaseService<Categoria>>();
            services.AddTransient<Cadastro.CadastroCategoria>();

            // Medicamento
            services.AddTransient<IBaseRepository<Medicamento>,
                BaseRepository<Medicamento>>();

            services.AddTransient<IValidator<Medicamento>,
                MedicamentoValidator>();

            services.AddTransient<IBaseService<Medicamento>,
                BaseService<Medicamento>>();

            services.AddTransient<Cadastro.cadastroMedicamento>();

            // Lote
            services.AddTransient<IBaseRepository<Lote>,
                BaseRepository<Lote>>();

            services.AddTransient<IValidator<Lote>,
                LoteValidator>();

            services.AddTransient<IBaseService<Lote>,
                BaseService<Lote>>();

            services.AddTransient<Cadastro.cadastrodeLote>();

            // Venda
            services.AddTransient<FarmaciaService.VendaService>();

            services.AddTransient<Cadastro.CadastroVenda>();

            ServiceProvider = services.BuildServiceProvider();
        }
    }
}