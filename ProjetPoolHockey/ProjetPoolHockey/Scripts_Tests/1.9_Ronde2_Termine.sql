
	USE ProjetPoolHockeyContext
	GO

	UPDATE Rondes
	SET Statut = 2
	WHERE Numero = 2
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 3, Equipe2_Score = 4
	WHERE Id IN (9)
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 4, Equipe2_Score = 3
	WHERE Id IN (10, 11)
	GO

	UPDATE Series
	SET GagnantId = 11
	WHERE Id = 9
	GO

	UPDATE Series
	SET GagnantId = 8
	WHERE Id = 10
	GO

	UPDATE Series
	SET GagnantId = 20
	WHERE Id = 11
	GO

	UPDATE Series
	SET Statut = 2
	WHERE Id IN (9,10,11)
	GO

	UPDATE Choix
	SET EstBon = 1
	FROM Choix Ch
	INNER JOIN Predictions Pr
	ON Ch.PredictionId = Pr.Id
	INNER JOIN Series Se
	ON Pr.SerieId = Se.Id
	WHERE EquipeId IN (8,11,20) AND Se.RondeId = 2
	GO