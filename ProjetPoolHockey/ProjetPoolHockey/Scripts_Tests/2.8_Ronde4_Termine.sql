
	USE ProjetPoolHockeyContext
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 4, Equipe2_Score = 1
	WHERE Id IN (15)
	GO


	UPDATE Series
	SET GagnantId = 8
	WHERE Id = 15
	GO

	UPDATE Series
	SET Statut = 2
	WHERE Id IN (15)
	GO

	UPDATE Rondes
	SET Statut = 2
	WHERE Id = 4
	GO

	UPDATE Choix
	SET EstBon = 1
	FROM Choix Ch
	INNER JOIN Predictions Pr
	ON Ch.PredictionId = Pr.Id
	INNER JOIN Series Se
	ON Pr.SerieId = Se.Id
	WHERE EquipeId IN (8) AND Se.RondeId = 4
	GO