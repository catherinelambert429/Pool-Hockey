	
	USE ProjetPoolHockeyContext
	GO

	INSERT INTO Predictions (ParticipantId, SerieId)
	VALUES 	(2, 13), (2, 14),
			(3, 13), (3, 14),
			(4, 13), (4, 14),
			(5, 13), (5, 14)
	GO

	INSERT INTO Choix (Point, EstBon, EquipeId, Logo, PredictionId)
	VALUES
	(1, 0, 11, 'https://content.sportslogos.net/logos/1/10/full/dallas_stars_logo_primary_2022_sportslogosnet-4332.png', 49),
	(10, 0, 25, 'https://content.sportslogos.net/logos/1/6/full/carolina_hurricanes_logo_primary_20004386.png', 50),

	(7, 0, 11, 'https://content.sportslogos.net/logos/1/10/full/dallas_stars_logo_primary_2022_sportslogosnet-4332.png', 51),
	(11, 0, 20, 'https://content.sportslogos.net/logos/1/13/full/florida_panthers_logo_primary_20174924.png', 52),

	(9, 0, 8, 'https://content.sportslogos.net/logos/1/6114/full/vegas_golden_knights_logo_primary_20185183.png', 53),
	(10, 0, 20, 'https://content.sportslogos.net/logos/1/13/full/florida_panthers_logo_primary_20174924.png', 54),

	(6, 0, 11, 'https://content.sportslogos.net/logos/1/10/full/dallas_stars_logo_primary_2022_sportslogosnet-4332.png', 55),
	(10, 0, 25, 'https://content.sportslogos.net/logos/1/6/full/carolina_hurricanes_logo_primary_20004386.png', 56)
	GO