#if DEBUG
global using AppHostEntryPoint = Projects.Amiasea_Aspire_Capability_Architect_AppHost;
#else
global using AppHostEntryPoint = global::Program;
#endif
