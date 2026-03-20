
	USE ProjetPoolHockeyContext
	GO

	UPDATE Rondes
	SET Statut = 2
	WHERE Numero = 3
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 2, Equipe2_Score = 4
	WHERE Id IN (13)
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 4, Equipe2_Score = 0
	WHERE Id IN (14)
	GO

	UPDATE Series
	SET GagnantId = 8
	WHERE Id = 13
	GO

	UPDATE Series
	SET GagnantId = 20
	WHERE Id = 14
	GO

	UPDATE Series
	SET Statut = 2
	WHERE Id IN (13,14)
	GO

	UPDATE Choix
	SET EstBon = 1
	FROM Choix Ch
	INNER JOIN Predictions Pr
	ON Ch.PredictionId = Pr.Id
	INNER JOIN Series Se
	ON Pr.SerieId = Se.Id
	WHERE EquipeId IN (8,20) AND Se.RondeId = 3
	GO