using Account.API.Models;
using AutoMapper;
using LitApp.Account.BLL.ModelsDto;
using LitApp.Account.DAL.Models.Entity;

namespace Account.API.Mapper
{
    public class ApiMapperProfile 
    {

        public static MapperConfiguration RegisterMaps()
        {
            var mapperConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<AccountRegistrationDto, AccountEntity>();
                config.CreateMap<AccountEntity, AccountResponseDto>()
                    .ForMember(x => x.Id, opt => opt.MapFrom(src => src.Id))
                    .ForMember(x => x.Email, opt => opt.MapFrom(src => src.Email))
                    .ForMember(x => x.Created, opt => opt.MapFrom(src => src.Created));
                config.CreateMap<AccountRegistration, AccountRegistrationDto>();
                config.CreateMap<AccountResponseDto, AccountResponseModel>();
                config.CreateMap<AuthModel, AuthDto>();
                config.CreateMap<TokenResponseDto, TokenResponseModel>();
                config.CreateMap<UserRegistrationModel, UserRegistrationDto>();
                config.CreateMap<UserRegistrationDto, UserDto>();
                config.CreateMap<UserDto, UserResponseModel>();
            });

            return mapperConfig;
        }
    }
}
