
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;


namespace _4EPlatForm.Infrastructure.Context
{
    public class ContextSeed
    {
        private static AppDBContext _dbContext;
        public static IConfiguration _configuration;
        private static IServiceProvider _serviceProvider;
        public static void Seed(AppDBContext appDbContext, IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _configuration = configuration;
            _dbContext = appDbContext;
            _dbContext.Database.EnsureCreated();
            _serviceProvider = serviceProvider;

            // var configuration = _serviceProvider.GetRequiredService<IConfiguration>();
            var defaultDataEnabled = _configuration.GetValue<bool>("IsSeedData");
            Seed_LK_MedalType();
            if (defaultDataEnabled)
            {
                Seed_Categories();

                Seed_Medal();
                Seed_SubMedal();
                Seed_User();
                Seed_Org();

            }
        }

        private static void Seed_LK_MedalType()
        {
            try
            {

                string LK_MedalTypeJson = File.ReadAllText(@"SeedData" + Path.DirectorySeparatorChar + "LK_MedalType_SeedData.json");
                var LK_MedalTypeJsonTypes = JsonConvert.DeserializeObject<List<LK_MedalType>>(LK_MedalTypeJson);

                if (LK_MedalTypeJsonTypes != null && LK_MedalTypeJsonTypes.Any())
                {
                    _dbContext.Database.OpenConnection();
                    try
                    {
                        //  _dbContext.Database.ExecuteSqlRaw("SET IDENTITY_INSERT [Categories] ON");
                        if (!_dbContext.LK_MedalType.Any())
                        {
                            foreach (var LK_MedalType in LK_MedalTypeJsonTypes)
                            {
                                LK_MedalType.CreatedOn = DateTime.Now;
                            }

                            _dbContext.LK_MedalType.AddRange(LK_MedalTypeJsonTypes);

                            _dbContext.SaveChanges();
                        }
                        else
                        {
                            var existingLK_MedalType = _dbContext.LK_MedalType.ToList();
                            var newLK_MedalType = LK_MedalTypeJsonTypes
                                .Where(na => !existingLK_MedalType.Any(ea => ea.NameEn == na.NameEn))
                                .ToList();

                            if (newLK_MedalType.Any())
                            {
                                foreach (var LK_MedalType in newLK_MedalType)
                                {
                                    LK_MedalType.CreatedOn = DateTime.Now;
                                }

                                _dbContext.LK_MedalType.AddRange(newLK_MedalType);
                                _dbContext.SaveChanges();
                            }
                        }

                    }

                    finally
                    {
                        _dbContext.Database.CloseConnection();
                    }
                }
            }



            catch { }
        }
        private static void Seed_Categories()
        {
            try
            {

                string CategoriesJson = File.ReadAllText(@"SeedData" + Path.DirectorySeparatorChar + "Category_SeedData.json");
                var CategoriesIsotypes = JsonConvert.DeserializeObject<List<Category>>(CategoriesJson);

                if (CategoriesIsotypes != null && CategoriesIsotypes.Any())
                {
                    _dbContext.Database.OpenConnection();
                    try
                    {
                        //  _dbContext.Database.ExecuteSqlRaw("SET IDENTITY_INSERT [Categories] ON");
                        if (!_dbContext.Categories.Any())
                        {
                            foreach (var LK_IntegrationType in CategoriesIsotypes)
                            {
                                LK_IntegrationType.CreatedOn = DateTime.Now;
                            }

                            _dbContext.Categories.AddRange(CategoriesIsotypes);

                            _dbContext.SaveChanges();
                        }
                        else
                        {
                            var existingCategories = _dbContext.Categories.ToList();
                            var newCategories = CategoriesIsotypes
                                .Where(na => !existingCategories.Any(ea => ea.Name == na.Name))
                                .ToList();

                            if (newCategories.Any())
                            {
                                foreach (var Agreement in newCategories)
                                {
                                    Agreement.CreatedOn = DateTime.Now;
                                }

                                _dbContext.Categories.AddRange(newCategories);
                                _dbContext.SaveChanges();
                            }
                        }

                    }

                    finally
                    {
                        _dbContext.Database.CloseConnection();
                    }
                }
            }



            catch { }
        }

        private static void Seed_Medal()
        {
            try
            {
                string MedalJson = File.ReadAllText(@"SeedData" + Path.DirectorySeparatorChar + "Medal_SeedData.json");
                var MedalTypes = JsonConvert.DeserializeObject<List<Medal>>(MedalJson);

                if (MedalTypes != null && MedalTypes.Any())
                {
                    _dbContext.Database.OpenConnection();
                    try
                    {
                        // _dbContext.Database.ExecuteSqlRaw("SET IDENTITY_INSERT [Medals] ON");
                        if (!_dbContext.Medals.Any())
                        {
                            foreach (var LK_IntegrationType in MedalTypes)
                            {
                                LK_IntegrationType.CreatedOn = DateTime.Now;
                            }

                            _dbContext.Medals.AddRange(MedalTypes);

                            _dbContext.SaveChanges();
                        }

                    }
                    finally
                    {
                        _dbContext.Database.CloseConnection();
                    }
                }

            }
            catch { }
        }
        private static void Seed_SubMedal()
        {
            try
            {

                string SubMedalJson = File.ReadAllText(@"SeedData" + Path.DirectorySeparatorChar + "SubMedal_SeedData.json");
                var SubMedalTypes = JsonConvert.DeserializeObject<List<SubMedal>>(SubMedalJson);

                if (SubMedalTypes != null && SubMedalTypes.Any())
                {
                    _dbContext.Database.OpenConnection();
                    try
                    {
                        // _dbContext.Database.ExecuteSqlRaw("SET IDENTITY_INSERT [Medals] ON");
                        if (!_dbContext.SubMedals.Any())
                        {
                            foreach (var LK_IntegrationType in SubMedalTypes)
                            {
                                LK_IntegrationType.CreatedOn = DateTime.Now;
                            }

                            _dbContext.SubMedals.AddRange(SubMedalTypes);

                            _dbContext.SaveChanges();
                        }

                    }
                    finally
                    {
                        _dbContext.Database.CloseConnection();
                    }
                }
            }
            catch { }
        }
        private static void Seed_User()
        {
            try
            {

                string UserJson = File.ReadAllText(@"SeedData" + Path.DirectorySeparatorChar + "User_SeedData.json");
                var UserTypes = JsonConvert.DeserializeObject<List<User>>(UserJson);

                if (UserTypes != null && UserTypes.Any())
                {
                    _dbContext.Database.OpenConnection();
                    try
                    {
                        // _dbContext.Database.ExecuteSqlRaw("SET IDENTITY_INSERT [Medals] ON");
                        if (!_dbContext.Users.Any())
                        {
                            foreach (var LK_IntegrationType in UserTypes)
                            {
                                LK_IntegrationType.CreatedOn = DateTime.Now;
                            }

                            _dbContext.Users.AddRange(UserTypes);

                            _dbContext.SaveChanges();
                        }

                    }
                    finally
                    {
                        _dbContext.Database.CloseConnection();
                    }
                }
            }
            catch { }
        }
        private static void Seed_Org()
        {
            try
            {

                string OrgJson = File.ReadAllText(@"SeedData" + Path.DirectorySeparatorChar + "Org_SeedData.json");
                var OrgTypes = JsonConvert.DeserializeObject<List<Org>>(OrgJson);

                if (OrgTypes != null && OrgTypes.Any())
                {
                    _dbContext.Database.OpenConnection();
                    try
                    {
                        // _dbContext.Database.ExecuteSqlRaw("SET IDENTITY_INSERT [Medals] ON");
                        if (!_dbContext.Orgs.Any())
                        {
                            foreach (var LK_IntegrationType in OrgTypes)
                            {
                                LK_IntegrationType.CreatedOn = DateTime.Now;
                            }

                            _dbContext.Orgs.AddRange(OrgTypes);

                            _dbContext.SaveChanges();
                        }

                    }
                    finally
                    {
                        _dbContext.Database.CloseConnection();
                    }
                }
            }
            catch { }
        }

    }
}












