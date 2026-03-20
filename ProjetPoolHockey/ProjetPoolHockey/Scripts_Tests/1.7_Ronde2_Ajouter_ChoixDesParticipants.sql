	
	USE ProjetPoolHockeyContext
	GO

	INSERT INTO Predictions (ParticipantId, SerieId)
	VALUES 	(2, 9), (2, 10), (2, 11), (2, 12),
			(3, 9), (3, 10), (3, 11), (3, 12),
			(4, 9), (4, 10), (4, 11), (4, 12),
			(5, 9), (5, 10), (5, 11), (5, 12)
	GO

	INSERT INTO Choix (Point, EstBon, EquipeId, Logo, PredictionId)
	VALUES
	(13, 0, 11, 'https://content.sportslogos.net/logos/1/10/full/dallas_stars_logo_primary_2022_sportslogosnet-4332.png', 33),
	(7, 0, 3, 'https://content.sportslogos.net/logos/1/12/full/edmonton_oilers_logo_primary_2023_sportslogosnet-2985.png', 34),
	(2, 0, 20, 'https://content.sportslogos.net/logos/1/13/full/florida_panthers_logo_primary_20174924.png', 35),
	(6, 0, 25, 'https://content.sportslogos.net/logos/1/6/full/carolina_hurricanes_logo_primary_20004386.png', 36),	

	(5, 0, 11, 'https://content.sportslogos.net/logos/1/10/full/dallas_stars_logo_primary_2022_sportslogosnet-4332.png', 37),
	(14, 0, 3, 'https://content.sportslogos.net/logos/1/12/full/edmonton_oilers_logo_primary_2023_sportslogosnet-2985.png', 38),
	(13, 0, 20, 'https://content.sportslogos.net/logos/1/13/full/florida_panthers_logo_primary_20174924.png', 39),
	(9, 0, 25, 'https://content.sportslogos.net/logos/1/6/full/carolina_hurricanes_logo_primary_20004386.png', 40),

	(11, 0, 11, 'https://content.sportslogos.net/logos/1/10/full/dallas_stars_logo_primary_2022_sportslogosnet-4332.png', 41),
	(4, 0, 8, 'https://content.sportslogos.net/logos/1/6114/full/vegas_golden_knights_logo_primary_20185183.png', 42),
	(6, 0, 24, 'https://content.sportslogos.net/logos/1/28/full/8761_toronto_maple_leafs-primary-2017.png', 43),
	(8, 0, 25, 'https://content.sportslogos.net/logos/1/6/full/carolina_hurricanes_logo_primary_20004386.png', 44),

	(12, 0, 11, 'https://content.sportslogos.net/logos/1/10/full/dallas_stars_logo_primary_2022_sportslogosnet-4332.png', 45),
	(1, 0, 3, 'https://content.sportslogos.net/logos/1/12/full/edmonton_oilers_logo_primary_2023_sportslogosnet-2985.png', 46),
	(13, 0, 24, 'https://content.sportslogos.net/logos/1/28/full/8761_toronto_maple_leafs-primary-2017.png', 47),
	(4, 0, 27, 'https://content.sportslogos.net/logos/1/18/full/32tfs723a3bes0p0hb4hgcy1u.png', 48)
	GO