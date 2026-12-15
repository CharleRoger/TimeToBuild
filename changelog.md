# 0.4.0
- Changed formula variable formatting from snake_case to PascalCase. Note that time constants remain lower case (`year`, `day`, `hour`, `minute`, `second`).
- Removed ScrapYard as a dependency and replaced its functionality with a native part tracker and part store.
  - Part tracker:
    - The usage of a part is tracked by four counters which can be referenced in time formulae:
      - `NumPartBuilds` counts each unique part of this kind which has been fully constructed.
      - `NumPartFlights` counts each unique part of this kind which has been present on a launched vessel.
      - `NumVesselBuilds` counts each vessel which has been fully constructed containing a part of this kind.
      - `NumVesselFlights` counts each vessel which has been launched containing a part of this kind.
  - Part store:
    - Recovered parts are automatically added to the store with a unique id.
    - Stored parts are automatically used when a vessel begins constructed.
    - If a reused part has a greater dry mass or cost than the state stored at recovery, the difference will be treated as a new part when computing build times.
# 0.3.1
- Changed Development time for vessels to base its rate calculation on the level of the R&D facility rather than the VAB or SPH.
- Added the ability to configure "dry resources" which contribute to the `dry_mass` of a vehicle in time formulae.
  - In the default configuration, the following resources are considered dry: `SolidFuel`, `PSPC`, `PBAN`, `HTPB`.
# 0.3.0
- Changed `BuildTime` formulae to be configured as a single `TimeFormula` node with three fields: `Work`, `Rate` and `Overhead`.
- Added the ability to define `ResearchTime` nodes in a `TimeToBuildProfile` which control time taken to unlock tech tree nodes.
  - In the default configuration, research takes 60*sqrt(cost/5) days.
# 0.2.2
- Added "Warp to next morning" button to build-completion launch dialog.
# 0.2.1
- Fixed "Warp to earliest launch" and "Warp to next morning" buttons.
- Re-enabled editor and launchpad/runway launch site selector (note that launching from the launchpad/runway is still disabled).
# 0.2.0
- Split `BuildTime` `Formula` into `WorkFormula`, `RateFormula` and `OverheadFormula`, where the total time is computed as `Work / Rate + Overhead`.
- Added "Start build" option to editor build dialog:
  - Vessel build progress continues in the background.
  - Currently, each of the VAB and SPH can only construct one vessel at a time.
  - An alarm is added at the estimated completion date.
  - Upon completion, another dialog pops up wherever you are with a button to launch to vessel.
# 0.1.0
- Initial pre-release.