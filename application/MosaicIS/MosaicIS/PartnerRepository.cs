using System.Collections.Generic;
using System.Data.SQLite;

namespace MosaicIS.Core.DAL.Repositories
{
    public class PartnerRepository
    {
        public List<Partner> GetAllPartners()
        {
            var partners = new List<Partner>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT p.*, pt.TypeName 
                             FROM Partners p 
                             JOIN PartnerTypes pt ON p.PartnerTypeID = pt.PartnerTypeID";

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        partners.Add(new Partner
                        {
                            PartnerID = reader.GetInt32(0),
                            PartnerTypeID = reader.GetInt32(1),
                            CompanyName = reader.GetString(2),
                            LegalAddress = reader.GetString(3),
                            INN = reader.GetString(4),
                            DirectorName = reader.GetString(5),
                            Phone = reader.IsDBNull(6) ? null : reader.GetString(6),
                            Email = reader.IsDBNull(7) ? null : reader.GetString(7),
                            Rating = reader.GetInt32(9),
                            CreatedDate = reader.GetDateTime(10)
                        });
                    }
                }
            }

            return partners;
        }
    }
}