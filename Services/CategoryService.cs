using Grpc.Core;
using GrpcVentasService.Data;
using GrpcVentasService.Models;
using GrpcVentasService.Protos;
using Microsoft.EntityFrameworkCore;

namespace GrpcVentasService.Services
{
    public class CategoryService : Categoria.CategoriaBase
    {

        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public override async Task<CategoriaResponse> CrearCategoria(CategoriaRequest request,
            ServerCallContext context)
        {
            var category = new Category
            {
                Categoryname = request.Name,
                Description = request.Description,
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return new CategoriaResponse
            {
                Id = category.Categoryid,
                Name = category.Categoryname,
                Description = category.Description,
            };
        }

        public override async Task<CategoriaResponse> ObtenerCategoria(CategoriaRequest request,
            ServerCallContext context)
        {
            var categories = await _context.Categories.FindAsync(request.Id);
            if (categories == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound,
                    "Categoria no encontrada"));
            }
            return new CategoriaResponse
            {
                Id = categories.Categoryid,
                Name = categories.Categoryname,
                Description = categories.Description,
            };
        }

        public override async Task<CategoriaResponse> ActualizarCategoria(CategoriaRequest request,
            ServerCallContext context)
        {
            var categories = await _context.Categories.FindAsync(request.Id);
            if (categories == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound,
                    "Categoria no encontrada"));
            }
            categories.Categoryname = request.Name;
            categories.Description = request.Description;
            await _context.SaveChangesAsync();
            return new CategoriaResponse
            {
                Id = categories.Categoryid,
                Name = categories.Categoryname,
                Description = categories.Description,
            };
        }

        public override async Task ListarCategoria(CategoriaRequest request, IServerStreamWriter<CategoriaResponse> responseStream, ServerCallContext context)
        {
            var categories = await _context.Categories.ToListAsync();
            foreach (var category in categories)
            {
                await responseStream.WriteAsync(
                    new CategoriaResponse
                    {
                        Id = category.Categoryid,
                        Name = category.Categoryname,
                        Description = category.Description,
                    });
            }
        }


    }
}
