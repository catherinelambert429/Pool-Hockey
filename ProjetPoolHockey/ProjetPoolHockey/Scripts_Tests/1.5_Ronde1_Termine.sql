
	USE ProjetPoolHockeyContext
	GO

	UPDATE Rondes
	SET Statut = 2
	WHERE Numero = 1
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 4, Equipe2_Score = 3
	WHERE Id IN (1,2,3,4,7,8)
	GO

	UPDATE SerieEquipes
	SET Equipe1_Score = 3, Equipe2_Score = 4
	WHERE Id IN (5,6)
	GO

	UPDATE Series
	SET GagnantId = 6
	WHERE Id = 1
	GO

	UPDATE Series
	SET GagnantId = 3
	WHERE Id = 4
	GO

	UPDATE Series
	SET GagnantId = 20
	WHERE Id = 5
	GO

	UPDATE Series
	SET GagnantId = 24
	WHERE Id = 6
	GO

	UPDATE Series
	SET GagnantId = 27
	WHERE Id = 8
	GO

	UPDATE Series
	SET Statut = 2
	WHERE Id IN (1,4,5,6,8)
	GO

	UPDATE Choix
	SET EstBon = 1
	FROM Choix Ch
	INNER JOIN Predictions Pr
	ON Ch.PredictionId = Pr.Id
	INNER JOIN Series Se
	ON Pr.SerieId = Se.Id
	WHERE EquipeId IN (3,6,20,24,27) AND Se.RondeId = 1
	GO