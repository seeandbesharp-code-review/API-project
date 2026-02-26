using AutoMapper;
using Dto;
using Repository;
using Repository.Models;

namespace Services
{
    public class UserServices : IUserServices
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IPasswordService _passwordService;

        public UserServices(IUserRepository userRepository, IMapper mapper, IPasswordService passwordService)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _passwordService = passwordService;
        }

        public async Task<IEnumerable<User>> GetUsers()
        {
            return await _userRepository.GetUsers();
        }

        public async Task<DtoUser_Name_Gmail?> GetUserById(int id)
        {
            var user = await _userRepository.GetUserById(id);
            var result = _mapper.Map<User, DtoUser_Name_Gmail>(user);
            return result;
        }

        public async Task<DtoUser_Id_Name> AddNewUser(DtoUser_Name_Password_Gmail user)
        {
            int strength = _passwordService.getStrengthByPassword(user.PasswordHash);
            if (strength >= 2)
            {
                var mappedUser = _mapper.Map<DtoUser_Name_Password_Gmail, User>(user);
                var result = await _userRepository.AddNewUser(mappedUser);
                var dtoUser = _mapper.Map<User, DtoUser_Id_Name>(result);
                return dtoUser;
            }
            return null;
        }

        public async Task<DtoUser_Id_Name?> Login(DtoUser_Gmail_Password value)
        {
            var mappedUser = _mapper.Map<DtoUser_Gmail_Password, User>(value);
            var user = await _userRepository.Login(mappedUser);
            var dtoUser = _mapper.Map<User, DtoUser_Id_Name>(user);
            if (dtoUser != null)
                return dtoUser;
            return null;
        }
        public async Task<DtoUser_Id_Name> update(int id, DtoUser_Name_Password_Gmail user)
        {
          
            int d = _passwordService.getStrengthByPassword(user.PasswordHash);
            if (d >= 2)
            {
                var a = _mapper.Map<DtoUser_Name_Password_Gmail, User>(user);
                var res = await _r.update(id,a);
                var DtoUser = _mapper.Map<User, DtoUser_Id_Name>(res);
                return DtoUser;
            }
            return null;
        }
        public void Delete(int id)
        {
            _r.Delete(id);
        }

    }
}
