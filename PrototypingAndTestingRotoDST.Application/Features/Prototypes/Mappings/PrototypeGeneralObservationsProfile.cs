using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Commands.Create;
using PrototypingAndTestingRotoDST.Application.Features.Prototypes.PrototypeGeneralObservations.Dtos;
using PrototypingAndTestingRotoDST.Domain.Entities.Prototypes;

namespace PrototypingAndTestingRotoDST.Application.Features.Prototypes.Mappings
{
    public class PrototypeGeneralObservationsProfile : Profile
    {
        public PrototypeGeneralObservationsProfile()
        {
            // Encja -> DTO (do wyświetlania)
            CreateMap<PrototypeGeneralObservation, GeneralObservationDto>();

            // Create DTO -> Encja (przy dodawaniu)
            CreateMap<CreateGeneralObservationDto, PrototypeGeneralObservation>()
                .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));

            CreateMap<CreateGeneralObservationDto, CreateGeneralObservationCommand>();

            //// (opcjonalnie) Update DTO -> Encja, jeżeli przewidujesz edycję później
            //CreateMap<UpdatePrototypeGeneralObservationDto, PrototypeGeneralObservation>();
        }
    }
}
