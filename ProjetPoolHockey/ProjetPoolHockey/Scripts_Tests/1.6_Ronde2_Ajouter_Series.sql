
	USE ProjetPoolHockeyContext
	GO

	UPDATE Rondes
	SET Statut = 1
	WHERE Numero = 2
	GO

	--INSERT INTO Rondes (Numero, Statut, SaisonId)
	--VALUES (2, 1, 1)
	--GO

	INSERT INTO Series (Statut, GagnantId, RondeId)
	VALUES (1, NULL, 2),
			(1, NULL, 2),
			(1, NULL, 2),
			(1, NULL, 2)
	GO

	INSERT INTO SerieEquipes (Equipe1Id, Equipe1_Score, Equipe2Id, Equipe2_Score, SerieId)
	VALUES (6,0,11,0,9),
			(8,0,3,0,10),
			(20,0,24,0,11),
			(25,0,27,0,12)
	GO