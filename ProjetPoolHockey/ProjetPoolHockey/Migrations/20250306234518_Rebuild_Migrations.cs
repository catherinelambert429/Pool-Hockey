using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProjetPoolHockey.Migrations
{
    /// <inheritdoc />
    public partial class Rebuild_Migrations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Pseudo = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Cellulaire = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Courriel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MotPasse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstAvise = table.Column<bool>(type: "bit", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Equipes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AbreviationNom = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Logo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Association = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Section = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ClassementAssociation = table.Column<int>(type: "int", nullable: false),
                    ClassementSection = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Groupes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CodeInvitation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Admin_ParticipantId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groupes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Saisons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Statut = table.Column<int>(type: "int", nullable: false),
                    DateDebut = table.Column<DateOnly>(type: "date", nullable: false),
                    DateFin = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Saisons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GroupeParticipant",
                columns: table => new
                {
                    GroupesId = table.Column<int>(type: "int", nullable: false),
                    ParticipantsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupeParticipant", x => new { x.GroupesId, x.ParticipantsId });
                    table.ForeignKey(
                        name: "FK_GroupeParticipant_AspNetUsers_ParticipantsId",
                        column: x => x.ParticipantsId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GroupeParticipant_Groupes_GroupesId",
                        column: x => x.GroupesId,
                        principalTable: "Groupes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Rondes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Statut = table.Column<int>(type: "int", nullable: false),
                    SaisonId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rondes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rondes_Saisons_SaisonId",
                        column: x => x.SaisonId,
                        principalTable: "Saisons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Series",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Statut = table.Column<int>(type: "int", nullable: false),
                    GagnantId = table.Column<int>(type: "int", nullable: true),
                    RondeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Series", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Series_Rondes_RondeId",
                        column: x => x.RondeId,
                        principalTable: "Rondes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Predictions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParticipantId = table.Column<int>(type: "int", nullable: false),
                    SerieId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Predictions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Predictions_AspNetUsers_ParticipantId",
                        column: x => x.ParticipantId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Predictions_Series_SerieId",
                        column: x => x.SerieId,
                        principalTable: "Series",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SerieEquipes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Equipe1Id = table.Column<int>(type: "int", nullable: false),
                    Equipe1_Score = table.Column<int>(type: "int", nullable: false),
                    Equipe2Id = table.Column<int>(type: "int", nullable: false),
                    Equipe2_Score = table.Column<int>(type: "int", nullable: false),
                    SerieId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SerieEquipes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SerieEquipes_Equipes_Equipe1Id",
                        column: x => x.Equipe1Id,
                        principalTable: "Equipes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SerieEquipes_Equipes_Equipe2Id",
                        column: x => x.Equipe2Id,
                        principalTable: "Equipes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SerieEquipes_Series_SerieId",
                        column: x => x.SerieId,
                        principalTable: "Series",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Choix",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Point = table.Column<int>(type: "int", nullable: false),
                    EstBon = table.Column<bool>(type: "bit", nullable: false),
                    EquipeId = table.Column<int>(type: "int", nullable: false),
                    Logo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PredictionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Choix", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Choix_Predictions_PredictionId",
                        column: x => x.PredictionId,
                        principalTable: "Predictions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { 1, null, "admin", "ADMIN" },
                    { 2, null, "participant", "PARTICIPANT" }
                });

            migrationBuilder.InsertData(
                table: "Equipes",
                columns: new[] { "Id", "AbreviationNom", "Association", "ClassementAssociation", "ClassementSection", "Logo", "Nom", "Section" },
                values: new object[,]
                {
                    { 1, "ANA", "Ouest", 1, 1, "https://content.sportslogos.net/logos/1/1736/full/anaheim_ducks_logo_primary_20253347.png", "Anaheim Ducks", "Pacifique" },
                    { 2, "CGY", "Ouest", 2, 2, "https://content.sportslogos.net/logos/1/5/full/calgary_flames_logo_primary_20212695.png", "Calgary Flames", "Pacifique" },
                    { 3, "EDM", "Ouest", 3, 3, "https://content.sportslogos.net/logos/1/12/full/edmonton_oilers_logo_primary_2023_sportslogosnet-2985.png", "Edmonton Oilers", "Pacifique" },
                    { 4, "LAK", "Ouest", 4, 4, "https://content.sportslogos.net/logos/1/14/full/los_angeles_kings_logo_primary_2025_sportslogosnet-7860.png", "Los Angeles Kings", "Pacifique" },
                    { 5, "SJS", "Ouest", 5, 5, "https://content.sportslogos.net/logos/1/26/full/san_jose_sharks-primary_20099429.png", "San Jose Sharks", "Pacifique" },
                    { 6, "SEA", "Ouest", 6, 6, "https://content.sportslogos.net/logos/1/6740/full/seattle_kraken_logo_primary_dark_20229947.png", "Seattle Kraken", "Pacifique" },
                    { 7, "VAN", "Ouest", 7, 7, "https://content.sportslogos.net/logos/1/29/full/2084_vancouver_canucks-primary-2020.png", "Vancouver Canucks", "Pacifique" },
                    { 8, "VGK", "Ouest", 8, 8, "https://content.sportslogos.net/logos/1/6114/full/vegas_golden_knights_logo_primary_20185183.png", "Vegas Golden Knights", "Pacifique" },
                    { 9, "CHI", "Ouest", 9, 9, "https://content.sportslogos.net/logos/1/7/full/56.png", "Chicago Blackhawks", "Centrale" },
                    { 10, "COL", "Ouest", 10, 10, "https://content.sportslogos.net/logos/1/8/full/64.png", "Colorado Avalanche", "Centrale" },
                    { 11, "DAL", "Ouest", 11, 11, "https://content.sportslogos.net/logos/1/10/full/dallas_stars_logo_primary_2022_sportslogosnet-4332.png", "Dallas Stars", "Centrale" },
                    { 12, "MIN", "Ouest", 12, 12, "https://content.sportslogos.net/logos/1/15/full/8810_minnesota_wild-primary-2014.png", "Minnesota Wild", "Centrale" },
                    { 13, "NSH", "Ouest", 13, 13, "https://content.sportslogos.net/logos/1/17/full/lvchw3qfsun2e7oc02kh2zxb6.png", "Nashville Predators", "Centrale" },
                    { 14, "STL", "Ouest", 14, 14, "https://content.sportslogos.net/logos/1/25/full/187.png", "St. Louis Blues", "Centrale" },
                    { 15, "UTA", "Ouest", 15, 15, "https://content.sportslogos.net/logos/1/6902/full/utah_hockey_club_logo_primary_2025_sportslogosnet-8095.png", "Utah Hockey Club", "Centrale" },
                    { 16, "WPG", "Ouest", 16, 16, "https://content.sportslogos.net/logos/1/3050/full/z9qyy9xqoxfjn0njxgzoy2rwk.png", "Winnipeg Jets", "Centrale" },
                    { 17, "BOS", "Est", 1, 1, "https://content.sportslogos.net/logos/1/3/full/boston_bruins_logo_primary_2025_sportslogosnet-7260.png", "Boston Bruins", "Atlantique" },
                    { 18, "BUF", "Est", 2, 2, "https://content.sportslogos.net/logos/1/4/full/buffalo_sabres_logo_primary_20212495.png", "Buffalo Sabres", "Atlantique" },
                    { 19, "DET", "Est", 3, 3, "https://content.sportslogos.net/logos/1/11/full/yo3wysbjtagzmwj37tb11u0fh.png", "Detroit Red Wings", "Atlantique" },
                    { 20, "FLA", "Est", 4, 4, "https://content.sportslogos.net/logos/1/13/full/florida_panthers_logo_primary_20174924.png", "Florida Panthers", "Atlantique" },
                    { 21, "MTL", "Est", 5, 5, "https://content.sportslogos.net/logos/1/16/full/montreal_canadiens_logo_primary_20001687.png", "Montreal Canadiens", "Atlantique" },
                    { 22, "OTT", "Est", 6, 6, "https://content.sportslogos.net/logos/1/21/full/1129_ottawa_senators-primary-2021.png", "Ottawa Senators", "Atlantique" },
                    { 23, "TBL", "Est", 7, 7, "https://content.sportslogos.net/logos/1/27/full/tampa_bay_lightning_logo_primary_20124022.png", "Tampa Bay Lightning", "Atlantique" },
                    { 24, "TOR", "Est", 8, 8, "https://content.sportslogos.net/logos/1/28/full/8761_toronto_maple_leafs-primary-2017.png", "Toronto Maple Leafs", "Atlantique" },
                    { 25, "CAR", "Est", 9, 9, "https://content.sportslogos.net/logos/1/6/full/carolina_hurricanes_logo_primary_20004386.png", "Carolina Hurricanes", "M�tropolitaine" },
                    { 26, "CBJ", "Est", 10, 10, "https://content.sportslogos.net/logos/1/9/full/jhepegs329pc7ugyypebl28wg.png", "Columbus Blue Jackets", "M�tropolitaine" },
                    { 27, "NJD", "Est", 11, 11, "https://content.sportslogos.net/logos/1/18/full/32tfs723a3bes0p0hb4hgcy1u.png", "New Jersey Devils", "M�tropolitaine" },
                    { 28, "NYI", "Est", 12, 12, "https://content.sportslogos.net/logos/1/19/full/3911_new_york_islanders-primary-2018.png", "New York Islanders", "M�tropolitaine" },
                    { 29, "NYR", "Est", 13, 13, "https://content.sportslogos.net/logos/1/20/full/new_york_rangers-primary_20006777.png", "New York Rangers", "M�tropolitaine" },
                    { 30, "PHI", "Est", 14, 14, "https://content.sportslogos.net/logos/1/22/full/philadelphia_flyers_logo_primary_2024_sportslogosnet-3145.png", "Philadelphia Flyers", "M�tropolitaine" },
                    { 31, "PIT", "Est", 15, 15, "https://content.sportslogos.net/logos/1/24/full/pittsburgh_penguins_logo_primary_20177954.png", "Pittsburgh Penguins", "M�tropolitaine" },
                    { 32, "WSH", "Est", 16, 16, "https://content.sportslogos.net/logos/1/30/full/llrs2zxi127vkqgcsvfb.png", "Washington Capitals", "M�tropolitaine" }
                });

            migrationBuilder.InsertData(
                table: "Groupes",
                columns: new[] { "Id", "Admin_ParticipantId", "CodeInvitation", "Nom" },
                values: new object[,]
                {
                    { 1, "Admin1", "INV123", "Groupe A" },
                    { 2, "Admin2", "INV456", "Groupe B" }
                });

            migrationBuilder.InsertData(
                table: "Saisons",
                columns: new[] { "Id", "DateDebut", "DateFin", "Nom", "Statut" },
                values: new object[] { 1, new DateOnly(2024, 10, 4), new DateOnly(2025, 4, 17), "2024-2025", 1 });

            migrationBuilder.InsertData(
                table: "Rondes",
                columns: new[] { "Id", "Numero", "SaisonId", "Statut" },
                values: new object[,]
                {
                    { 1, 1, 1, 1 },
                    { 2, 2, 1, 0 },
                    { 3, 3, 1, 0 },
                    { 4, 4, 1, 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Choix_PredictionId",
                table: "Choix",
                column: "PredictionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GroupeParticipant_ParticipantsId",
                table: "GroupeParticipant",
                column: "ParticipantsId");

            migrationBuilder.CreateIndex(
                name: "IX_Predictions_ParticipantId",
                table: "Predictions",
                column: "ParticipantId");

            migrationBuilder.CreateIndex(
                name: "IX_Predictions_SerieId",
                table: "Predictions",
                column: "SerieId");

            migrationBuilder.CreateIndex(
                name: "IX_Rondes_SaisonId",
                table: "Rondes",
                column: "SaisonId");

            migrationBuilder.CreateIndex(
                name: "IX_SerieEquipes_Equipe1Id",
                table: "SerieEquipes",
                column: "Equipe1Id");

            migrationBuilder.CreateIndex(
                name: "IX_SerieEquipes_Equipe2Id",
                table: "SerieEquipes",
                column: "Equipe2Id");

            migrationBuilder.CreateIndex(
                name: "IX_SerieEquipes_SerieId",
                table: "SerieEquipes",
                column: "SerieId");

            migrationBuilder.CreateIndex(
                name: "IX_Series_RondeId",
                table: "Series",
                column: "RondeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Choix");

            migrationBuilder.DropTable(
                name: "GroupeParticipant");

            migrationBuilder.DropTable(
                name: "SerieEquipes");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Predictions");

            migrationBuilder.DropTable(
                name: "Groupes");

            migrationBuilder.DropTable(
                name: "Equipes");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Series");

            migrationBuilder.DropTable(
                name: "Rondes");

            migrationBuilder.DropTable(
                name: "Saisons");
        }
    }
}
