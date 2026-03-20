
	USE ProjetPoolHockeyContext
	GO

	-- UPDATE pour SerieEquipes --
	UPDATE SerieEquipes
	SET Equipe1_Score = 0, Equipe2_Score = 2
	WHERE Id = 13
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 2, Equipe2_Score = 0
	WHERE Id = 14
	GO