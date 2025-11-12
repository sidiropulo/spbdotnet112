using System.Reflection;
using Application.Interfaces;
using Domain.DTO.Common;

using Infrastructure.Blockchain.Factories;
using Web.Api;

namespace ArchitectureTests;

public abstract class BaseTest
{
    protected static readonly Assembly DomainAssembly = typeof(GeneratedWalletResult).Assembly;
    protected static readonly Assembly ApplicationAssembly = typeof(IPinataService).Assembly;
    protected static readonly Assembly InfrastructureAssembly = typeof(Web3Factory).Assembly;
    protected static readonly Assembly PresentationAssembly = typeof(Program).Assembly;
}