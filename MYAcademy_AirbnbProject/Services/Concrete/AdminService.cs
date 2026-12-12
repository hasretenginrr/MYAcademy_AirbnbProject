using AutoMapper;
using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Data;
using MYAcademy_AirbnbProject.Dtos.AdminDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class AdminService : IAdminService
    {
        private readonly IMongoCollection<Admin> _adminCollection;
        private readonly IPasswordHasher<Admin> _passwordHasher;
        private readonly IMapper _mapper;

        public AdminService(MongoDbContext context, IPasswordHasher<Admin> passwordHasher, IMapper mapper)
        {
            _adminCollection = context.Admins;
            _passwordHasher = passwordHasher;
            _mapper = mapper;
        }

      
        public async Task<ResultAdminDto?> ValidateCredentialsAsync(LoginAdminDto loginDto)
        {
            var admin = await _adminCollection
                .Find(x => x.UserName == loginDto.UserName && x.IsActive)
                .FirstOrDefaultAsync();

            if (admin is null)
                return null;

            var result = _passwordHasher.VerifyHashedPassword(admin, admin.PasswordHash, loginDto.Password);

            return result == PasswordVerificationResult.Failed
                ? null
                : _mapper.Map<ResultAdminDto>(admin);
        }
    }
}
