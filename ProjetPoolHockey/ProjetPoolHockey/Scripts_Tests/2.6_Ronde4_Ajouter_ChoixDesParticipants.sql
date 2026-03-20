	
	USE ProjetPoolHockeyContext
	GO

	INSERT INTO Predictions (ParticipantId, SerieId)
	VALUES 	(2, 15),
			(3, 15),
			(4, 15),
			(5, 15)
	GO

	INSERT INTO Choix (Point, EstBon, EquipeId, Logo, PredictionId)
	VALUES
	(15, 0, 8, 'https://content.sportslogos.net/logos/1/6114/full/vegas_golden_knights_logo_primary_20185183.png', 57),

	(15, 0, 20, 'https://content.sportslogos.net/logos/1/13/full/florida_panthers_logo_primary_20174924.png', 58),

	(12, 0, 8, 'https://content.sportslogos.net/logos/1/6114/full/vegas_golden_knights_logo_primary_20185183.png', 59),

	(8, 0, 8, 'https://content.sportslogos.net/logos/1/6114/full/vegas_golden_knights_logo_primary_20185183.png', 60)
	GO