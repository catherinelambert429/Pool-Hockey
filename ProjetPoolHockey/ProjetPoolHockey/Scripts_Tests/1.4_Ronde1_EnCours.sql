
	USE ProjetPoolHockeyContext
	GO

	-- UPDATE pour SerieEquipes --
	UPDATE SerieEquipes
	SET Equipe1_Score = 1, Equipe2_Score = 2
	WHERE Id = 1
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 4, Equipe2_Score = 2
	WHERE Id = 2
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 4, Equipe2_Score = 3
	WHERE Id = 3
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 3, Equipe2_Score = 2
	WHERE Id = 4
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 2, Equipe2_Score = 2
	WHERE Id = 5
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 1, Equipe2_Score = 3
	WHERE Id = 6
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 4, Equipe2_Score = 2
	WHERE Id = 7
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 3, Equipe2_Score = 1
	WHERE Id = 8
	GO

	-- UPDATE pour Series --
	UPDATE Series
	SET GagnantId = 11, Statut = 2
	WHERE Id = 2
	GO

	UPDATE Series
	SET GagnantId = 8, Statut = 2
	WHERE Id = 3
	GO

	UPDATE Series
	SET GagnantId = 25, Statut = 2
	WHERE Id = 7
	GO

	-- UPDATE pour Choix --
	UPDATE Choix
	SET EstBon = 1
	WHERE EquipeId IN (8,11,25)
	GO