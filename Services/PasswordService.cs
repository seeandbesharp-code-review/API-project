using AutoMapper;

namespace Services
{
    public class PasswordService : IPasswordService
    {
        private readonly IMapper _mapper;

        public PasswordService(IMapper mapper)
        {
            _mapper = mapper;
        }

        public int getStrengthByPassword(string password)
        {
            var result = Zxcvbn.Core.EvaluatePassword(password);
            int strength = result.Score;
            return strength;
        }
    }
}