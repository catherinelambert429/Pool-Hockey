	USE ProjetPoolHockeyContext
	GO

	-- UPDATE pour SerieEquipes --
	UPDATE SerieEquipes
	SET Equipe1_Score = 2, Equipe2_Score = 1
	WHERE Id = 15
	GO