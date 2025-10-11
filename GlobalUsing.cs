// External libraries
global using MediatR;
global using System.Reflection;
global using FluentValidation;
global using System.Text.Json;
global using Microsoft.Extensions.Caching.Memory;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.Logging;
global using Microsoft.AspNetCore.Http;
global using FluentValidation.Results;
global using System.Collections.Generic;
global using System.Linq;
global using System.Threading;
global using System.Threading.Tasks;


// Project namespaces
global using netflix_clone_shared.Idempotence;
global using netflix_clone_shared.Behaviors;
global using netflix_clone_shared.Results;
global using netflix_clone_shared.CQRS;
global using netflix_clone_shared.Exceptions.Base;
