
	USE ProjetPoolHockeyContext
	GO

	INSERT INTO Predictions (ParticipantId, SerieId)
	VALUES 	(2, 1), (2, 2), (2, 3), (2, 4), (2, 5), (2, 6), (2, 7), (2, 8),
			(3, 1), (3, 2), (3, 3), (3, 4), (3, 5), (3, 6), (3, 7), (3, 8),
			(4, 1), (4, 2), (4, 3), (4, 4), (4, 5), (4, 6), (4, 7), (4, 8),
			(5, 1), (5, 2), (5, 3), (5, 4), (5, 5), (5, 6), (5, 7), (5, 8)
	GO

	INSERT INTO Choix (Point, EstBon, EquipeId, Logo, PredictionId)
	VALUES
	(9, 0, 10, 'https://content.sportslogos.net/logos/1/8/full/64.png', 1),
	(5, 0, 12, 'https://content.sportslogos.net/logos/1/15/full/8810_minnesota_wild-primary-2014.png', 2),
	(14, 0, 8, 'https://content.sportslogos.net/logos/1/6114/full/vegas_golden_knights_logo_primary_20185183.png', 3),
	(4, 0, 4, 'https://content.sportslogos.net/logos/1/14/full/los_angeles_kings_logo_primary_2025_sportslogosnet-7860.png', 4),
	(8, 0, 17, 'https://content.sportslogos.net/logos/1/3/full/boston_bruins_logo_primary_2025_sportslogosnet-7260.png', 5),
	(3, 0, 23, 'https://content.sportslogos.net/logos/1/27/full/tampa_bay_lightning_logo_primary_20124022.png', 6),
	(11, 0, 25, 'https://content.sportslogos.net/logos/1/6/full/carolina_hurricanes_logo_primary_20004386.png', 7),
	(12, 0, 27, 'https://content.sportslogos.net/logos/1/18/full/32tfs723a3bes0p0hb4hgcy1u.png', 8),

	(10, 0, 10, 'https://content.sportslogos.net/logos/1/8/full/64.png', 9),
	(2, 0, 12, 'https://content.sportslogos.net/logos/1/15/full/8810_minnesota_wild-primary-2014.png', 10),
	(12, 0, 8, 'https://content.sportslogos.net/logos/1/6114/full/vegas_golden_knights_logo_primary_20185183.png', 11),
	(3, 0, 3, 'https://content.sportslogos.net/logos/1/12/full/edmonton_oilers_logo_primary_2023_sportslogosnet-2985.png', 12),
	(8, 0, 20, 'https://content.sportslogos.net/logos/1/13/full/florida_panthers_logo_primary_20174924.png', 13),
	(4, 0, 23, 'https://content.sportslogos.net/logos/1/27/full/tampa_bay_lightning_logo_primary_20124022.png', 14),
	(6, 0, 25, 'https://content.sportslogos.net/logos/1/6/full/carolina_hurricanes_logo_primary_20004386.png', 15),
	(1, 0, 29, 'https://content.sportslogos.net/logos/1/20/full/new_york_rangers-primary_20006777.png', 16),

	(14, 0, 10, 'https://content.sportslogos.net/logos/1/8/full/64.png', 17),
	(2, 0, 11, 'https://content.sportslogos.net/logos/1/10/full/dallas_stars_logo_primary_2022_sportslogosnet-4332.png', 18),
	(7, 0, 8, 'https://content.sportslogos.net/logos/1/6114/full/vegas_golden_knights_logo_primary_20185183.png', 19),
	(13, 0, 3, 'https://content.sportslogos.net/logos/1/12/full/edmonton_oilers_logo_primary_2023_sportslogosnet-2985.png', 20),
	(15, 0, 17, 'https://content.sportslogos.net/logos/1/3/full/boston_bruins_logo_primary_2025_sportslogosnet-7260.png', 21),
	(1, 0, 24, 'https://content.sportslogos.net/logos/1/28/full/8761_toronto_maple_leafs-primary-2017.png', 22),
	(3, 0, 25, 'https://content.sportslogos.net/logos/1/6/full/carolina_hurricanes_logo_primary_20004386.png', 23),
	(5, 0, 29, 'https://content.sportslogos.net/logos/1/20/full/new_york_rangers-primary_20006777.png', 24),

	(15, 0, 10, 'https://content.sportslogos.net/logos/1/8/full/64.png', 25),
	(7, 0, 11, 'https://content.sportslogos.net/logos/1/10/full/dallas_stars_logo_primary_2022_sportslogosnet-4332.png', 26),
	(11, 0, 8, 'https://content.sportslogos.net/logos/1/6114/full/vegas_golden_knights_logo_primary_20185183.png', 27),
	(9, 0, 3, 'https://content.sportslogos.net/logos/1/12/full/edmonton_oilers_logo_primary_2023_sportslogosnet-2985.png', 28),
	(14, 0, 17, 'https://content.sportslogos.net/logos/1/3/full/boston_bruins_logo_primary_2025_sportslogosnet-7260.png', 29),
	(2, 0, 23, 'https://content.sportslogos.net/logos/1/27/full/tampa_bay_lightning_logo_primary_20124022.png', 30),
	(3, 0, 25, 'https://content.sportslogos.net/logos/1/6/full/carolina_hurricanes_logo_primary_20004386.png', 31),
	(5, 0, 29, 'https://content.sportslogos.net/logos/1/20/full/new_york_rangers-primary_20006777.png', 32);