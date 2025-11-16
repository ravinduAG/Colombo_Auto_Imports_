using AutoMapper;
using ColomboAutoImports.Core.Entities;
using ColomboAutoImports.Core.Interfaces.Repositories;
using ColomboAutoImports.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ColomboAutoImports.Infrastructure.Repositories
{
    public class VehicleDetailsRepository : IVehicleDetailsRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public VehicleDetailsRepository(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<BrandDto>> GetBrandsAsync()
        {
            List<BrandEntity> brandEntities = await _context.Brands
                .OrderBy(b => b.Name)
                .ToListAsync();

            return _mapper.Map<List<BrandDto>>(brandEntities);
        }

        public async Task<List<ModelDto>> GetModelsByBrandIdAsync(int brandId)
        {
            List<ModelEntity> modelEntities = await _context.Models
                .Where(m => m.BrandId == brandId)
                .OrderBy(m => m.Name)
                .ToListAsync();

            return _mapper.Map<List<ModelDto>>(modelEntities);
        }

        public async Task<List<SubModelDto>> GetSubModelsByModelIdAsync(int modelId)
        {
            List<SubModelEntity> subModelEntities = await _context.SubModels
                .Where(s => s.ModelId == modelId)
                .OrderBy(s => s.Name)
                .ToListAsync();

            return _mapper.Map<List<SubModelDto>>(subModelEntities);
        }
    }
}
