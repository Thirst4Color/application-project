using MosaicIS.Core.DAL.Repositories;
using System.Collections.Generic;

namespace MosaicIS.Core.BLL.Services
{
    public class PartnerService
    {
        private PartnerRepository _partnerRepository;

        public PartnerService()
        {
            _partnerRepository = new PartnerRepository();
        }

        public List<Partner> GetAllPartners()
        {
            return _partnerRepository.GetAllPartners();
        }
        public void AddPartner(Partner partner)
        {
            // TODO: Реализовать добавление в БД
        }

        public void UpdatePartner(Partner partner)
        {
            // TODO: Реализовать обновление
        }

        public void DeletePartner(int partnerId)
        {
            // TODO: Реализовать удаление
        }
    }
}