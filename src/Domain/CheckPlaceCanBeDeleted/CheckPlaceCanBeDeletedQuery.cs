// Mileage: Journey Tracker
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2022

using Jeebs.Auth.Data.Ids;
using Jeebs.Cqrs;
using Mileage.Persistence.Common;
using Mileage.Persistence.Common.Ids;

namespace Mileage.Domain.CheckPlaceCanBeDeleted;

/// <inheritdoc cref="CheckPlaceCanBeDeletedHandler"/>
/// <param name="UserId"></param>
/// <param name="Id"></param>
public sealed record class CheckPlaceCanBeDeletedQuery(
	AuthUserId UserId,
	PlaceId Id
) : Query<DeleteOperation>, IWithId<PlaceId, long>, IWithUserId;
