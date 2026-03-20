
	USE ProjetPoolHockeyContext
	GO

	-- UPDATE pour SerieEquipes --
	UPDATE SerieEquipes
	SET Equipe1_Score = 2, Equipe2_Score = 3
	WHERE Id = 9
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 2, Equipe2_Score = 3
	WHERE Id = 10
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 3, Equipe2_Score = 2
	WHERE Id = 11
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 4, Equipe2_Score = 3
	WHERE Id = 12
	GO

	-- UPDATE pour Series --
	UPDATE Series
	SET GagnantId = 25, Statut = 2
	WHERE Id = 12
	GO


	-- UPDATE pour Choix --
	UPDATE Choix
	SET EstBon = 1
	FROM Choix Ch
	INNER JOIN Predictions Pr
	ON Ch.PredictionId = Pr.Id
	INNER JOIN Series Se
	ON Pr.SerieId = Se.Id
	WHERE EquipeId IN (25) AND Se.RondeId = 2
	GO