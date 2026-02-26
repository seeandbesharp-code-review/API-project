using AutoMapper;
using Dto;
using Repository;
using Repository.Models;

namespace Services
{
    public class StyleService : IStyleService
    {
        private readonly IStyleRepository _styleRepository;
        private readonly IMapper _mapper;

        public StyleService(IStyleRepository styleRepository, IMapper mapper)
        {
            _styleRepository = styleRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DtoStyleIdName>> GetStyles()
        {
            var styles = await _styleRepository.GetStyles();
            var result = _mapper.Map<List<Style>, List<DtoStyleIdName>>(styles);
            return result;
        }
    }
}
