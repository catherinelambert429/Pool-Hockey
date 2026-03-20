
	USE ProjetPoolHockeyContext
	GO

	UPDATE Rondes
	SET Statut = 1
	WHERE Numero = 4
	GO

	--INSERT INTO Rondes (Numero, Statut, SaisonId)
	--VALUES (4, 1, 1)
	--GO

	INSERT INTO Series (Statut, GagnantId, RondeId)
	VALUES (1, NULL, 4)
	GO

	INSERT INTO SerieEquipes (Equipe1Id, Equipe1_Score, Equipe2Id, Equipe2_Score, SerieId)
	VALUES (8,0,20,0,15)
	GO