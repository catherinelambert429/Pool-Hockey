
	USE ProjetPoolHockeyContext
	GO

	UPDATE Rondes
	SET Statut = 1
	WHERE Numero = 3
	GO

	--INSERT INTO Rondes (Numero, Statut, SaisonId)
	--VALUES (3, 1, 1)
	--GO

	INSERT INTO Series (Statut, GagnantId, RondeId)
	VALUES (1, NULL, 3),
			(1, NULL, 3)
	GO

	INSERT INTO SerieEquipes (Equipe1Id, Equipe1_Score, Equipe2Id, Equipe2_Score, SerieId)
	VALUES (11,0,8,0,13),
			(20,0,25,0,14)
	GO