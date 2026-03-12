using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using omar_engine.Models;

namespace omar_engine.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var services = scope.ServiceProvider;
            
            var context = services.GetRequiredService<AppDbContext>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            await context.Database.EnsureCreatedAsync();

            if (await context.Studios.AnyAsync())
            {
                return;
            }

            var studios = new List<Studio>
            {
                new Studio { Nom = "CD Projekt RED", Pays = "Pologne" },
                new Studio { Nom = "Rockstar Games", Pays = "États-Unis" },
                new Studio { Nom = "Naughty Dog", Pays = "États-Unis" },
                new Studio { Nom = "Ubisoft", Pays = "France" },
                new Studio { Nom = "FromSoftware", Pays = "Japon" },
                new Studio { Nom = "Nintendo EPD", Pays = "Japon" },
                new Studio { Nom = "Bethesda Game Studios", Pays = "États-Unis" },
                new Studio { Nom = "Square Enix", Pays = "Japon" },
                new Studio { Nom = "Capcom", Pays = "Japon" },
                new Studio { Nom = "Electronic Arts", Pays = "États-Unis" }
            };

            await context.Studios.AddRangeAsync(studios);
            await context.SaveChangesAsync();

            var jeux = new List<Jeu>
            {
                new Jeu { Titre = "The Witcher 3: Wild Hunt", Genre = "RPG", NoteMetacritic = 92, DateSortie = new DateTime(2015, 5, 19), StudioId = studios[0].Id },
                new Jeu { Titre = "Cyberpunk 2077", Genre = "RPG", NoteMetacritic = 86, DateSortie = new DateTime(2020, 12, 10), StudioId = studios[0].Id },
                new Jeu { Titre = "Grand Theft Auto V", Genre = "Action", NoteMetacritic = 97, DateSortie = new DateTime(2013, 9, 17), StudioId = studios[1].Id },
                new Jeu { Titre = "Red Dead Redemption 2", Genre = "Action", NoteMetacritic = 97, DateSortie = new DateTime(2018, 10, 26), StudioId = studios[1].Id },
                new Jeu { Titre = "The Last of Us Part II", Genre = "Action", NoteMetacritic = 93, DateSortie = new DateTime(2020, 6, 19), StudioId = studios[2].Id },
                new Jeu { Titre = "Uncharted 4: A Thief's End", Genre = "Action", NoteMetacritic = 93, DateSortie = new DateTime(2016, 5, 10), StudioId = studios[2].Id },
                new Jeu { Titre = "Assassin's Creed Valhalla", Genre = "Action", NoteMetacritic = 80, DateSortie = new DateTime(2020, 11, 10), StudioId = studios[3].Id },
                new Jeu { Titre = "Watch Dogs: Legion", Genre = "Action", NoteMetacritic = 72, DateSortie = new DateTime(2020, 10, 29), StudioId = studios[3].Id },
                new Jeu { Titre = "Elden Ring", Genre = "RPG", NoteMetacritic = 96, DateSortie = new DateTime(2022, 2, 25), StudioId = studios[4].Id },
                new Jeu { Titre = "Dark Souls III", Genre = "RPG", NoteMetacritic = 89, DateSortie = new DateTime(2016, 3, 24), StudioId = studios[4].Id },
                new Jeu { Titre = "The Legend of Zelda: Breath of the Wild", Genre = "Action", NoteMetacritic = 97, DateSortie = new DateTime(2017, 3, 3), StudioId = studios[5].Id },
                new Jeu { Titre = "Super Mario Odyssey", Genre = "Platform", NoteMetacritic = 97, DateSortie = new DateTime(2017, 10, 27), StudioId = studios[5].Id },
                new Jeu { Titre = "The Elder Scrolls V: Skyrim", Genre = "RPG", NoteMetacritic = 96, DateSortie = new DateTime(2011, 11, 11), StudioId = studios[6].Id },
                new Jeu { Titre = "Fallout 4", Genre = "RPG", NoteMetacritic = 84, DateSortie = new DateTime(2015, 11, 10), StudioId = studios[6].Id },
                new Jeu { Titre = "Final Fantasy VII Remake", Genre = "RPG", NoteMetacritic = 87, DateSortie = new DateTime(2020, 4, 10), StudioId = studios[7].Id },
                new Jeu { Titre = "Final Fantasy XVI", Genre = "RPG", NoteMetacritic = 87, DateSortie = new DateTime(2023, 6, 22), StudioId = studios[7].Id },
                new Jeu { Titre = "Resident Evil 4", Genre = "Horror", NoteMetacritic = 96, DateSortie = new DateTime(2023, 3, 24), StudioId = studios[8].Id },
                new Jeu { Titre = "Monster Hunter: World", Genre = "Action", NoteMetacritic = 90, DateSortie = new DateTime(2018, 1, 26), StudioId = studios[8].Id },
                new Jeu { Titre = "FIFA 23", Genre = "Sports", NoteMetacritic = 76, DateSortie = new DateTime(2022, 9, 30), StudioId = studios[9].Id },
                new Jeu { Titre = "Apex Legends", Genre = "Battle Royale", NoteMetacritic = 88, DateSortie = new DateTime(2019, 2, 4), StudioId = studios[9].Id }
            };

            await context.Jeux.AddRangeAsync(jeux);
            await context.SaveChangesAsync();

            var joueurs = new List<Joueurs>
            {
                new Joueurs { Pseudo = "GamerPro", Niveau = 85 },
                new Joueurs { Pseudo = "ShadowHunter", Niveau = 72 },
                new Joueurs { Pseudo = "DragonSlayer", Niveau = 90 },
                new Joueurs { Pseudo = "NightWolf", Niveau = 65 },
                new Joueurs { Pseudo = "ThunderStrike", Niveau = 78 },
                new Joueurs { Pseudo = "FireBlade", Niveau = 88 },
                new Joueurs { Pseudo = "IceQueen", Niveau = 70 },
                new Joueurs { Pseudo = "StormRider", Niveau = 82 }
            };

            await context.Joueurs.AddRangeAsync(joueurs);
            await context.SaveChangesAsync();

            var joueurJeux = new List<JoueurJeu>
            {
                new JoueurJeu { JoueurId = joueurs[0].Id, JeuId = jeux[0].Id, DateAchat = new DateTime(2020, 1, 15) },
                new JoueurJeu { JoueurId = joueurs[0].Id, JeuId = jeux[2].Id, DateAchat = new DateTime(2019, 5, 20) },
                new JoueurJeu { JoueurId = joueurs[0].Id, JeuId = jeux[8].Id, DateAchat = new DateTime(2022, 3, 1) },
                new JoueurJeu { JoueurId = joueurs[1].Id, JeuId = jeux[1].Id, DateAchat = new DateTime(2021, 2, 10) },
                new JoueurJeu { JoueurId = joueurs[1].Id, JeuId = jeux[4].Id, DateAchat = new DateTime(2020, 7, 5) },
                new JoueurJeu { JoueurId = joueurs[2].Id, JeuId = jeux[8].Id, DateAchat = new DateTime(2022, 2, 28) },
                new JoueurJeu { JoueurId = joueurs[2].Id, JeuId = jeux[10].Id, DateAchat = new DateTime(2017, 4, 10) },
                new JoueurJeu { JoueurId = joueurs[2].Id, JeuId = jeux[12].Id, DateAchat = new DateTime(2018, 6, 15) },
                new JoueurJeu { JoueurId = joueurs[3].Id, JeuId = jeux[3].Id, DateAchat = new DateTime(2018, 11, 1) },
                new JoueurJeu { JoueurId = joueurs[4].Id, JeuId = jeux[5].Id, DateAchat = new DateTime(2016, 6, 1) },
                new JoueurJeu { JoueurId = joueurs[4].Id, JeuId = jeux[6].Id, DateAchat = new DateTime(2020, 12, 1) },
                new JoueurJeu { JoueurId = joueurs[5].Id, JeuId = jeux[16].Id, DateAchat = new DateTime(2023, 4, 1) },
                new JoueurJeu { JoueurId = joueurs[5].Id, JeuId = jeux[17].Id, DateAchat = new DateTime(2018, 3, 1) },
                new JoueurJeu { JoueurId = joueurs[6].Id, JeuId = jeux[11].Id, DateAchat = new DateTime(2017, 11, 1) },
                new JoueurJeu { JoueurId = joueurs[7].Id, JeuId = jeux[13].Id, DateAchat = new DateTime(2016, 1, 1) },
                new JoueurJeu { JoueurId = joueurs[7].Id, JeuId = jeux[14].Id, DateAchat = new DateTime(2020, 5, 1) }
            };

            await context.JoueurJeux.AddRangeAsync(joueurJeux);
            await context.SaveChangesAsync();

            if (!await userManager.Users.AnyAsync())
            {
                var demoUser = new ApplicationUser
                {
                    UserName = "demo@omar-engine.com",
                    Email = "demo@omar-engine.com",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(demoUser, "Demo123!");
                if (result.Succeeded)
                {
                    Console.WriteLine("Demo user created: demo@omar-engine.com / Demo123!");
                }
            }
        }
    }
}

