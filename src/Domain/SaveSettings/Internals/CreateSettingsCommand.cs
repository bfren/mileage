// Mileage: Journey Tracker
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2022

using Jeebs.Auth.Data.Ids;
using Jeebs.Cqrs;
using Mileage.Persistence.Common;

namespace Mileage.Domain.SaveSettings.Internals;

/// <inheritdoc cref="CreateSettingsHandler"/>
/// <param name="UserId"></param>
/// <param name="Settings"></param>
internal sealed record class CreateSettingsCommand(
	AuthUserId UserId,
	Settings Settings
) : Command;
