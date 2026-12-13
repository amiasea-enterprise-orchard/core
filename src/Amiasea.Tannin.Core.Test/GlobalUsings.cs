#if DEBUG
global using AppHostEntryPoint = Projects.Amiasea_Aspire_Solution_Architect_AppHost;
#else
global using AppHostEntryPoint = global::Program;
#endif
