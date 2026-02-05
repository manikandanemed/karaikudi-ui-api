//using karaikudi.DTO;
//using karaikudi.Models;
//using karaikudi.Repository;

//namespace karaikudi.Service
//{
//    public interface IBusinessService
//    {
//        Task<long> CreateAsync(int categoryId, CreateBusinessDto dto);

//        Task<List<BusinessListDto>> GetByCategoryAsync(int categoryId);
//        Task<bool> UpdateAsync(long id, UpdateBusinessDto dto);
//        Task<bool> DeleteAsync(long id);
//    }


//    public class BusinessService : IBusinessService
//    {
//        private readonly IGenericRepository<Business> _repo;

//        public BusinessService(IGenericRepository<Business> repo)
//        {
//            _repo = repo;
//        }

//        public async Task<long> CreateAsync(int categoryId, CreateBusinessDto dto)
//        {
//            var business = new Business
//            {
//                CategoryId = categoryId,   // 👈 URL-la irunthu varudhu
//                Name = dto.Name,
//                MobileNo = dto.MobileNo,
//                Address = dto.Address,
//                Area = dto.Area,
//                IsActive = true
//            };

//            var result = await _repo.AddAsync(business);
//            return result.Id;
//        }




//        public async Task<List<BusinessListDto>> GetByCategoryAsync(int categoryId)
//        {
//            var data = await _repo.GetAllAsync();

//            return data
//                .Where(x => x.IsActive && x.CategoryId == categoryId)
//                .Select(x => new BusinessListDto
//                {
//                    Id = x.Id,
//                    CategoryId = x.CategoryId,
//                    CategoryName = x.Category.Name, // 👈 IMPORTANT
//                    Name = x.Name,
//                    MobileNo = x.MobileNo,
//                    Address = x.Address,
//                    Area = x.Area
//                })
//                .ToList();
//        }

//        public async Task<bool> UpdateAsync(long id, UpdateBusinessDto dto)
//        {
//            var entity = await _repo.GetByIdAsync(id);
//            if (entity == null) return false;

//            entity.Name = dto.Name;
//            entity.MobileNo = dto.MobileNo;
//            entity.Address = dto.Address;
//            entity.Area = dto.Area;

//            await _repo.UpdateAsync(entity);
//            return true;
//        }

//        public async Task<bool> DeleteAsync(long id)
//        {
//            var entity = await _repo.GetByIdAsync(id);
//            if (entity == null) return false;

//            entity.IsActive = false;
//            await _repo.UpdateAsync(entity);
//            return true;
//        }
//    }


//}



using karaikudi.DTO;
using karaikudi.Models;
using karaikudi.Repository;
using karaikudi.Data;
using Microsoft.EntityFrameworkCore;

namespace karaikudi.Service
{
    public interface IBusinessService
    {
        Task<long> CreateAsync(int categoryId, CreateBusinessDto dto);
        Task<List<BusinessListDto>> GetByCategoryAsync(int categoryId);
        Task<bool> UpdateAsync(long id, UpdateBusinessDto dto);
        Task<bool> DeleteAsync(long id);
    }

    public class BusinessService : IBusinessService
    {
        private readonly IGenericRepository<Business> _repo;
        private readonly AppDbContext _context;

        // ✅ DbContext inject pannrom (JOIN ku)
        public BusinessService(
            IGenericRepository<Business> repo,
            AppDbContext context)
        {
            _repo = repo;
            _context = context;
        }

        // ✅ CREATE BUSINESS


        public async Task<long> CreateAsync(int categoryId, CreateBusinessDto dto)
        {
            var business = new Business
            {
                CategoryId = categoryId,
                Name = dto.Name,
                MobileNo = dto.MobileNo,
                Address = dto.Address,
                Area = dto.Area,
                ImageUrl = dto.ImageUrl,   // ✅ HERE
                IsActive = true
            };

            var result = await _repo.AddAsync(business);
            return result.Id;
        }



        // ✅ GET BUSINESS BY CATEGORY (NO NULL ERROR)
        public async Task<List<BusinessListDto>> GetByCategoryAsync(int categoryId)
        {
            var data = await _context.Businesses
                .Include(x => x.Category)
                .Where(x => x.IsActive && x.CategoryId == categoryId)
                .ToListAsync();

            return data.Select(x => new BusinessListDto
            {
                Id = x.Id,
                CategoryId = x.CategoryId,

                // ✅ SAFE NULL HANDLING
                CategoryName = x.Category != null ? x.Category.Name : "",

                Name = x.Name,
                MobileNo = x.MobileNo,
                Address = x.Address,
                Area = x.Area,

                // ✅ IMAGE SAFE
                ImageUrl = string.IsNullOrEmpty(x.ImageUrl)
                    ? "default.jpg"
                    : x.ImageUrl
            }).ToList();
        }


        // ✅ UPDATE BUSINESS
        //public async Task<bool> UpdateAsync(long id, UpdateBusinessDto dto)
        //{
        //    var entity = await _repo.GetByIdAsync(id);
        //    if (entity == null) return false;

        //    entity.Name = dto.Name;
        //    entity.MobileNo = dto.MobileNo;
        //    entity.Address = dto.Address;
        //    entity.Area = dto.Area;

        //    await _repo.UpdateAsync(entity);
        //    return true;
        //}


        // ✅ UPDATE BUSINESS (WITH IMAGE SUPPORT)
        public async Task<bool> UpdateAsync(long id, UpdateBusinessDto dto)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;

            entity.Name = dto.Name;
            entity.MobileNo = dto.MobileNo;
            entity.Address = dto.Address;
            entity.Area = dto.Area;

            // ✅ IMAGE UPDATE (ONLY IF PROVIDED)
            if (!string.IsNullOrEmpty(dto.ImageUrl))
            {
                entity.ImageUrl = dto.ImageUrl;
            }

            await _repo.UpdateAsync(entity);
            return true;
        }


        // ✅ DELETE (SOFT DELETE)
        public async Task<bool> DeleteAsync(long id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;

            entity.IsActive = false;
            await _repo.UpdateAsync(entity);
            return true;
        }
    }
}
