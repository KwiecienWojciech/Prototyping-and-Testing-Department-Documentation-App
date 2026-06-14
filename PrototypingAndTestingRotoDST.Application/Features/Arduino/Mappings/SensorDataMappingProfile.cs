using AutoMapper;
using PrototypingAndTestingRotoDST.Application.SensorData.DTOs;
using PrototypingAndTestingRotoDST.Domain.Entities.Arduino;

public class SensorDataMappingProfile : Profile
{
    public SensorDataMappingProfile()
    {
        CreateMap<SensorData, SensorDataDto>();
    }
}
