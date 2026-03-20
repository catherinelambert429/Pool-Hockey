using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjetPoolHockey.Models;
using ProjetPoolHockey.Utility;

namespace ProjetPoolHockey.Data
{
	public class ProjetPoolHockeyContext : IdentityDbContext<Participant, IdentityRole<int>, int>
	{
		public ProjetPoolHockeyContext(DbContextOptions<ProjetPoolHockeyContext> options) : base(options) { }

		#region DbSets
		public DbSet<Participant> Participants { get; set; }

		public DbSet<Equipe> Equipes { get; set; }

		public DbSet<Groupe> Groupes { get; set; }

		public DbSet<Saison> Saisons { get; set; }

		public DbSet<Ronde> Rondes { get; set; }

		public DbSet<Serie> Series { get; set; }

		public DbSet<Choix> Choix { get; set; }

		public DbSet<Prediction> Predictions { get; set; }

		public DbSet<SerieEquipes> SerieEquipes { get; set; }
		#endregion

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			#region FluentAPI SerieEquipes
			modelBuilder.Entity<SerieEquipes>()
				.HasKey(se => se.Id);

			modelBuilder.Entity<SerieEquipes>()
				.HasOne(se => se.Equipe1)
				.WithMany(e => e.SerieEquipes)
				.HasForeignKey(se => se.Equipe1Id)
				.HasPrincipalKey(e => e.Id)
				.OnDelete(DeleteBehavior.NoAction);

			modelBuilder.Entity<SerieEquipes>()
				.HasOne(se => se.Equipe2)
				.WithMany()
				.HasForeignKey(se => se.Equipe2Id)
				.HasPrincipalKey(e => e.Id)
				.OnDelete(DeleteBehavior.NoAction);

			modelBuilder.Entity<SerieEquipes>()
				.HasOne(se => se.Serie)
				.WithMany(s => s.SerieEquipes)
				.HasForeignKey(se => se.SerieId)
				.HasPrincipalKey(e => e.Id)
				.OnDelete(DeleteBehavior.NoAction);
			#endregion

			#region SeedGroupe
			base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<Groupe>().HasData(
				new Groupe
				{
					Id = 1,
					Nom = "Groupe A",
					CodeInvitation = "INV123",
					Admin_ParticipantId = "Admin1",
					Participants = new List<Participant>()
				},
				new Groupe
				{
					Id = 2,
					Nom = "Groupe B",
					CodeInvitation = "INV456",
					Admin_ParticipantId = "Admin2",
					Participants = new List<Participant>()
				}
			);
			#endregion

			#region SeedEquipe
			modelBuilder.Entity<Equipe>().HasData(
				 // Division Pacifique
				 new Equipe { Id = 1, Nom = "Anaheim Ducks", AbreviationNom = "ANA", Logo = "https://content.sportslogos.net/logos/1/1736/full/anaheim_ducks_logo_primary_20253347.png", Association = "Ouest", Section = "Pacifique", ClassementAssociation = 1, ClassementSection = 1 },
				 new Equipe { Id = 2, Nom = "Calgary Flames", AbreviationNom = "CGY", Logo = "https://content.sportslogos.net/logos/1/5/full/calgary_flames_logo_primary_20212695.png", Association = "Ouest", Section = "Pacifique", ClassementAssociation = 2, ClassementSection = 2 },
				 new Equipe { Id = 3, Nom = "Edmonton Oilers", AbreviationNom = "EDM", Logo = "https://content.sportslogos.net/logos/1/12/full/edmonton_oilers_logo_primary_2023_sportslogosnet-2985.png", Association = "Ouest", Section = "Pacifique", ClassementAssociation = 3, ClassementSection = 3 },
				 new Equipe { Id = 4, Nom = "Los Angeles Kings", AbreviationNom = "LAK", Logo = "https://content.sportslogos.net/logos/1/14/full/los_angeles_kings_logo_primary_2025_sportslogosnet-7860.png", Association = "Ouest", Section = "Pacifique", ClassementAssociation = 4, ClassementSection = 4 },
				 new Equipe { Id = 5, Nom = "San Jose Sharks", AbreviationNom = "SJS", Logo = "https://content.sportslogos.net/logos/1/26/full/san_jose_sharks-primary_20099429.png", Association = "Ouest", Section = "Pacifique", ClassementAssociation = 5, ClassementSection = 5 },
				 new Equipe { Id = 6, Nom = "Seattle Kraken", AbreviationNom = "SEA", Logo = "https://content.sportslogos.net/logos/1/6740/full/seattle_kraken_logo_primary_dark_20229947.png", Association = "Ouest", Section = "Pacifique", ClassementAssociation = 6, ClassementSection = 6 },
				 new Equipe { Id = 7, Nom = "Vancouver Canucks", AbreviationNom = "VAN", Logo = "https://content.sportslogos.net/logos/1/29/full/2084_vancouver_canucks-primary-2020.png", Association = "Ouest", Section = "Pacifique", ClassementAssociation = 7, ClassementSection = 7 },
				 new Equipe { Id = 8, Nom = "Vegas Golden Knights", AbreviationNom = "VGK", Logo = "https://content.sportslogos.net/logos/1/6114/full/vegas_golden_knights_logo_primary_20185183.png", Association = "Ouest", Section = "Pacifique", ClassementAssociation = 8, ClassementSection = 8 },

				 // Division Centrale
				 new Equipe { Id = 9, Nom = "Chicago Blackhawks", AbreviationNom = "CHI", Logo = "https://content.sportslogos.net/logos/1/7/full/56.png", Association = "Ouest", Section = "Centrale", ClassementAssociation = 9, ClassementSection = 9 },
				 new Equipe { Id = 10, Nom = "Colorado Avalanche", AbreviationNom = "COL", Logo = "https://content.sportslogos.net/logos/1/8/full/64.png", Association = "Ouest", Section = "Centrale", ClassementAssociation = 10, ClassementSection = 10 },
				 new Equipe { Id = 11, Nom = "Dallas Stars", AbreviationNom = "DAL", Logo = "https://content.sportslogos.net/logos/1/10/full/dallas_stars_logo_primary_2022_sportslogosnet-4332.png", Association = "Ouest", Section = "Centrale", ClassementAssociation = 11, ClassementSection = 11 },
				 new Equipe { Id = 12, Nom = "Minnesota Wild", AbreviationNom = "MIN", Logo = "https://content.sportslogos.net/logos/1/15/full/8810_minnesota_wild-primary-2014.png", Association = "Ouest", Section = "Centrale", ClassementAssociation = 12, ClassementSection = 12 },
				 new Equipe { Id = 13, Nom = "Nashville Predators", AbreviationNom = "NSH", Logo = "https://content.sportslogos.net/logos/1/17/full/lvchw3qfsun2e7oc02kh2zxb6.png", Association = "Ouest", Section = "Centrale", ClassementAssociation = 13, ClassementSection = 13 },
				 new Equipe { Id = 14, Nom = "St. Louis Blues", AbreviationNom = "STL", Logo = "https://content.sportslogos.net/logos/1/25/full/187.png", Association = "Ouest", Section = "Centrale", ClassementAssociation = 14, ClassementSection = 14 },
				 new Equipe { Id = 15, Nom = "Utah Hockey Club", AbreviationNom = "UTA", Logo = "https://content.sportslogos.net/logos/1/6902/full/utah_hockey_club_logo_primary_2025_sportslogosnet-8095.png", Association = "Ouest", Section = "Centrale", ClassementAssociation = 15, ClassementSection = 15 },
				 new Equipe { Id = 16, Nom = "Winnipeg Jets", AbreviationNom = "WPG", Logo = "https://content.sportslogos.net/logos/1/3050/full/z9qyy9xqoxfjn0njxgzoy2rwk.png", Association = "Ouest", Section = "Centrale", ClassementAssociation = 16, ClassementSection = 16 },

				 // Division Atlantique
				 new Equipe { Id = 17, Nom = "Boston Bruins", AbreviationNom = "BOS", Logo = "https://content.sportslogos.net/logos/1/3/full/boston_bruins_logo_primary_2025_sportslogosnet-7260.png", Association = "Est", Section = "Atlantique", ClassementAssociation = 1, ClassementSection = 1 },
				 new Equipe { Id = 18, Nom = "Buffalo Sabres", AbreviationNom = "BUF", Logo = "https://content.sportslogos.net/logos/1/4/full/buffalo_sabres_logo_primary_20212495.png", Association = "Est", Section = "Atlantique", ClassementAssociation = 2, ClassementSection = 2 },
				 new Equipe { Id = 19, Nom = "Detroit Red Wings", AbreviationNom = "DET", Logo = "https://content.sportslogos.net/logos/1/11/full/yo3wysbjtagzmwj37tb11u0fh.png", Association = "Est", Section = "Atlantique", ClassementAssociation = 3, ClassementSection = 3 },
				 new Equipe { Id = 20, Nom = "Florida Panthers", AbreviationNom = "FLA", Logo = "https://content.sportslogos.net/logos/1/13/full/florida_panthers_logo_primary_20174924.png", Association = "Est", Section = "Atlantique", ClassementAssociation = 4, ClassementSection = 4 },
				 new Equipe { Id = 21, Nom = "Montreal Canadiens", AbreviationNom = "MTL", Logo = "https://content.sportslogos.net/logos/1/16/full/montreal_canadiens_logo_primary_20001687.png", Association = "Est", Section = "Atlantique", ClassementAssociation = 5, ClassementSection = 5 },
				 new Equipe { Id = 22, Nom = "Ottawa Senators", AbreviationNom = "OTT", Logo = "https://content.sportslogos.net/logos/1/21/full/1129_ottawa_senators-primary-2021.png", Association = "Est", Section = "Atlantique", ClassementAssociation = 6, ClassementSection = 6 },
				 new Equipe { Id = 23, Nom = "Tampa Bay Lightning", AbreviationNom = "TBL", Logo = "https://content.sportslogos.net/logos/1/27/full/tampa_bay_lightning_logo_primary_20124022.png", Association = "Est", Section = "Atlantique", ClassementAssociation = 7, ClassementSection = 7 },
				 new Equipe { Id = 24, Nom = "Toronto Maple Leafs", AbreviationNom = "TOR", Logo = "https://content.sportslogos.net/logos/1/28/full/8761_toronto_maple_leafs-primary-2017.png", Association = "Est", Section = "Atlantique", ClassementAssociation = 8, ClassementSection = 8 },

				 // Division M�tropolitaine
				 new Equipe { Id = 25, Nom = "Carolina Hurricanes", AbreviationNom = "CAR", Logo = "https://content.sportslogos.net/logos/1/6/full/carolina_hurricanes_logo_primary_20004386.png", Association = "Est", Section = "M�tropolitaine", ClassementAssociation = 9, ClassementSection = 9 },
				 new Equipe { Id = 26, Nom = "Columbus Blue Jackets", AbreviationNom = "CBJ", Logo = "https://content.sportslogos.net/logos/1/9/full/jhepegs329pc7ugyypebl28wg.png", Association = "Est", Section = "M�tropolitaine", ClassementAssociation = 10, ClassementSection = 10 },
				 new Equipe { Id = 27, Nom = "New Jersey Devils", AbreviationNom = "NJD", Logo = "https://content.sportslogos.net/logos/1/18/full/32tfs723a3bes0p0hb4hgcy1u.png", Association = "Est", Section = "M�tropolitaine", ClassementAssociation = 11, ClassementSection = 11 },
				 new Equipe { Id = 28, Nom = "New York Islanders", AbreviationNom = "NYI", Logo = "https://content.sportslogos.net/logos/1/19/full/3911_new_york_islanders-primary-2018.png", Association = "Est", Section = "M�tropolitaine", ClassementAssociation = 12, ClassementSection = 12 },
				 new Equipe { Id = 29, Nom = "New York Rangers", AbreviationNom = "NYR", Logo = "https://content.sportslogos.net/logos/1/20/full/new_york_rangers-primary_20006777.png", Association = "Est", Section = "M�tropolitaine", ClassementAssociation = 13, ClassementSection = 13 },
				 new Equipe { Id = 30, Nom = "Philadelphia Flyers", AbreviationNom = "PHI", Logo = "https://content.sportslogos.net/logos/1/22/full/philadelphia_flyers_logo_primary_2024_sportslogosnet-3145.png", Association = "Est", Section = "M�tropolitaine", ClassementAssociation = 14, ClassementSection = 14 },
				 new Equipe { Id = 31, Nom = "Pittsburgh Penguins", AbreviationNom = "PIT", Logo = "https://content.sportslogos.net/logos/1/24/full/pittsburgh_penguins_logo_primary_20177954.png", Association = "Est", Section = "M�tropolitaine", ClassementAssociation = 15, ClassementSection = 15 },
				 new Equipe { Id = 32, Nom = "Washington Capitals", AbreviationNom = "WSH", Logo = "https://content.sportslogos.net/logos/1/30/full/llrs2zxi127vkqgcsvfb.png", Association = "Est", Section = "M�tropolitaine", ClassementAssociation = 16, ClassementSection = 16 }
			);
			#endregion

			#region SeedSaison

			modelBuilder.Entity<Saison>().HasData(
				new Saison { Id = 1, Statut = Utility.Statut.EnCours, DateDebut = new DateOnly(2024, 10, 4), DateFin = new DateOnly(2025, 4, 17), Nom = "2024-2025" }
				);

			#endregion

			#region SeedRonde
			modelBuilder.Entity<Ronde>().HasData(
				// Saison 2025 (4 rondes)
				new Ronde { Id = 1, Numero = 1, Statut = Statut.EnCours, SaisonId = 1 },
				new Ronde { Id = 2, Numero = 2, Statut = Statut.EnAttente, SaisonId = 1 },
				new Ronde { Id = 3, Numero = 3, Statut = Statut.EnAttente, SaisonId = 1 },
				new Ronde { Id = 4, Numero = 4, Statut = Statut.EnAttente, SaisonId = 1 }

			);
			#endregion

			#region SeedRoles
			modelBuilder.Entity<IdentityRole<int>>().HasData(
				new IdentityRole<int> { Id = 1, Name = "admin", NormalizedName = "ADMIN" },
				new IdentityRole<int> { Id = 2, Name = "participant", NormalizedName = "PARTICIPANT" }
				);
			#endregion
		}

		#region SeedParticipants
		public static async Task SeedParticipant(ProjetPoolHockeyContext context, UserManager<Participant> userManager, RoleManager<IdentityRole<int>> roleManager)
		{
			string admin = "admin@email.com";
			var existingAdmin = await userManager.FindByEmailAsync(admin);
			if(existingAdmin == null)
			{
				var user = new Participant
				{
					UserName = admin,
					Pseudo = "admin",
					Nom = "admin",
					Prenom = "admin",
					MotPasse = "123456",
					Courriel = admin,
					Email = admin,
					EstAvise = false
				};

				var result = await userManager.CreateAsync(user, user.MotPasse);

				if (result.Succeeded)
				{
					await userManager.AddToRoleAsync(user, "admin");
				}
			}

			for (int i = 1; i <= 20; i++)
			{
				string email = $"user{i}@exemple.com";
				var existingUser = await userManager.FindByEmailAsync(email);

				if (existingUser == null)
				{
					var user = new Participant
					{
						UserName = email,
						Pseudo = "User" + i,
						Nom = "Nom" + i,
						Prenom = "Prenom" + i,
						Cellulaire = "1234567890",
						MotPasse = "123456",
						Courriel = "user"+i+"@exemple.com",
						Email = email,
						EstAvise = false
					};

					var result = await userManager.CreateAsync(user, user.MotPasse);

					if (result.Succeeded)
					{
						await userManager.AddToRoleAsync(user, "participant");
					}
				}
			}
		}
		#endregion
	}
			
}
