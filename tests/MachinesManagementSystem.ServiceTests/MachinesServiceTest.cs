using AutoFixture;
using Bogus;
using FluentAssertions;
using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Core.Services;
using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.RepositoryContracts;
using MachinesManagementSystem.Shared.DTO.Machines;
using MachinesManagementSystem.Shared.Enums;
using Microsoft.Extensions.Logging;
using Moq;

namespace MachinesManagementSystem.ServiceTests;

public class MachinesServiceTest
{
    private Faker _faker = new();
    private Fixture _fixture = new();
    private Mock<IMachinesRepository> _machinesRepositoryMock = new();
    private IMachinesService _machinesService;

    public MachinesServiceTest()
    {
        _machinesService = new MachinesService(_machinesRepositoryMock.Object,
            new Mock<ILogger<MachinesService>>().Object);
    }

    #region AddMachine

    [Fact]
    public async Task AddMachineShouldReturnMachineForValidRequest()
    {
        var request = _fixture.Build<MachineAddRequest>()
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .With(x => x.MachineName, _faker.Person.FirstName)
            .Create();
        _machinesRepositoryMock.Setup(x => x.AddMachine(It.IsAny<Machine>()))
            .ReturnsAsync(true);

        var result = await _machinesService.AddMachine(request);

        result.Should().NotBeNull();
        result.ConnectionStatus.Should().Be(ConnectionStatus.disconnected);
        result.IpAddress.Should().BeEquivalentTo(request.IpAddress);
        result.Name.Should().BeEquivalentTo(request.MachineName);
    }

    [Fact]
    public async Task AddMachineShouldReturnNullForEmptyIpAddress()
    {
        var request = _fixture.Build<MachineAddRequest>()
            .With(x => x.IpAddress, string.Empty)
            .With(x => x.MachineName, _faker.Person.FirstName)
            .Create();

        var result = await _machinesService.AddMachine(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task AddMachineShouldReturnNullForNullIpAddress()
    {
        var request = _fixture.Build<MachineAddRequest>()
            .With(x => x.IpAddress, value: null)
            .With(x => x.MachineName, _faker.Person.FirstName)
            .Create();

        var result = await _machinesService.AddMachine(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task AddMachineShouldReturnNullForInvalidIpAddress()
    {
        var request = _fixture.Build<MachineAddRequest>()
            .With(x => x.MachineName, _faker.Person.FirstName)
            .Create();

        var result = await _machinesService.AddMachine(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task AddMachineShouldReturnNullForEmptyMachineName()
    {
        var request = _fixture.Build<MachineAddRequest>()
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .With(x => x.MachineName, string.Empty)
            .Create();

        var result = await _machinesService.AddMachine(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task AddMachineShouldReturnNullForNullMachineName()
    {
        var request = _fixture.Build<MachineAddRequest>()
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .With(x => x.MachineName, value: null)
            .Create();

        var result = await _machinesService.AddMachine(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task AddMachineShouldReturnNullForTooLongMachineName()
    {
        var request = _fixture.Build<MachineAddRequest>()
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .With(x => x.MachineName, new string('a', 1001))
            .Create();

        var result = await _machinesService.AddMachine(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task AddMachineShouldReturnNullWhenMachineIsNotAddedInRepository()
    {
        var request = _fixture.Build<MachineAddRequest>()
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .With(x => x.MachineName, _faker.Person.FirstName)
            .Create();
        _machinesRepositoryMock.Setup(x => x.AddMachine(It.IsAny<Machine>()))
            .ReturnsAsync(false);

        var result = await _machinesService.AddMachine(request);

        result.Should().BeNull();
    }

    #endregion
    #region DeleteMachine

    [Fact]
    public async Task DeleteMachineShouldReturnTrueWhenMachineIsDeletedInRepository()
    {
        _machinesRepositoryMock.Setup(x => x.DeleteMachine(It.IsAny<Guid>()))
            .ReturnsAsync(true);

        var result = await _machinesService.DeleteMachine(_fixture.Create<MachineDeleteRequest>());

        result.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteMachineShouldReturnFalseWhenMachineIsNotDeletedInRepository()
    {
        _machinesRepositoryMock.Setup(x => x.DeleteMachine(It.IsAny<Guid>()))
            .ReturnsAsync(false);

        var result = await _machinesService.DeleteMachine(_fixture.Create<MachineDeleteRequest>());

        result.Should().BeFalse();
    }

    #endregion
    #region GetMachinesForService

    [Fact]
    public async Task GetMachinesForServiceShouldReturnMachinesForService()
    {
        var machines = _fixture.Build<Machine>()
            .With(x => x.MachineValueTypesToCheck, _fixture.Create<List<MachineDataValueTypeToCheck>>())
            .CreateMany()
            .ToList();
        _machinesRepositoryMock.Setup(x => x.GetMachinesForService())
            .ReturnsAsync(machines);

        var result = await _machinesService.GetMachinesForService();

        foreach(var machine in machines)
        {
            result.Should().ContainEquivalentOf(machine.ToForServiceResponse());
        }
    }

    #endregion
    #region GetMachinesForUser

    [Fact]
    public async Task GetMachinesForUserShouldReturnMachinesForUser()
    {
        var machines = _fixture.Build<Machine>()
            .With(x => x.MachineValueTypesToCheck, _fixture.Create<List<MachineDataValueTypeToCheck>>())
            .CreateMany()
            .ToList();
        _machinesRepositoryMock.Setup(x => x.GetMachinesForUser())
            .ReturnsAsync(machines);

        var result = await _machinesService.GetMachinesForUser();

        foreach(var machine in machines)
        {
            result.Should().ContainEquivalentOf(machine.ToResponse());
        }
    }

    #endregion
    #region UpdateMachine

    [Fact]
    public async Task UpdateMachineShouldReturnMachineForValidRequest()
    {
        var request = _fixture.Build<MachineUpdateRequest>()
            .With(x => x.IpAddress, _faker.Internet.Ip())
            .With(x => x.MachineName, _faker.Person.FirstName)
            .Create();
        _machinesRepositoryMock.Setup(x => x.UpdateMachine(It.IsAny<Machine>()))
            .ReturnsAsync(_fixture.Create<Machine>());

        var result = await _machinesService.UpdateMachine(request);

        result.Should().NotBeNull();
    }

    [Fact]
    public async Task UpdateMachineShouldReturnNullForEmptyIpAddress()
    {
        var request = _fixture.Build<MachineUpdateRequest>()
           .With(x => x.IpAddress, string.Empty)
           .With(x => x.MachineName, _faker.Person.FirstName)
           .Create();

        var result = await _machinesService.UpdateMachine(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateMachineShouldReturnNullForNullIpAddress()
    {
        var request = _fixture.Build<MachineUpdateRequest>()
           .With(x => x.IpAddress, value: null)
           .With(x => x.MachineName, _faker.Person.FirstName)
           .Create();

        var result = await _machinesService.UpdateMachine(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateMachineShouldReturnNullForInvalidIpAddress()
    {
        var request = _fixture.Build<MachineUpdateRequest>()
           .With(x => x.MachineName, _faker.Person.FirstName)
           .Create();

        var result = await _machinesService.UpdateMachine(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateMachineShouldReturnNullForEmptyMachineName()
    {
        var request = _fixture.Build<MachineUpdateRequest>()
            .With(x => x.IpAddress, _faker.Internet.Ip())
           .With(x => x.MachineName, string.Empty)
           .Create();

        var result = await _machinesService.UpdateMachine(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateMachineShouldReturnNullForNullMachineName()
    {
        var request = _fixture.Build<MachineUpdateRequest>()
            .With(x => x.IpAddress, _faker.Internet.Ip())
           .With(x => x.MachineName, value: null)
           .Create();

        var result = await _machinesService.UpdateMachine(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateMachineShouldReturnNullForTooLongMachineName()
    {
        var request = _fixture.Build<MachineUpdateRequest>()
            .With(x => x.IpAddress, _faker.Internet.Ip())
           .With(x => x.MachineName, new string('a', 1001))
           .Create();

        var result = await _machinesService.UpdateMachine(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateMachineShouldReturnNullWhenMachineIsNotUpdatedInRepository()
    {
        var request = _fixture.Build<MachineUpdateRequest>()
            .With(x => x.IpAddress, _faker.Internet.Ip())
           .With(x => x.MachineName, _faker.Person.FirstName)
           .Create();
        _machinesRepositoryMock.Setup(x => x.UpdateMachine(It.IsAny<Machine>()))
            .ReturnsAsync(value: null);

        var result = await _machinesService.UpdateMachine(request);

        result.Should().BeNull();
    }

    #endregion
    #region UpdateMachineConnectionStatus

    [Fact]
    public async Task UpdateMachineConnectionStatusShouldReturnTrueWhenMachineConnectionStatusIsUpdatedInRepository()
    {
        _machinesRepositoryMock.Setup(x => x.UpdateMachineConnectionStatus(It.IsAny<Guid>(),
            It.IsAny<ConnectionStatus>()))
            .ReturnsAsync(true);

        var result = await _machinesService.UpdateMachineConnectionStatus(_fixture.Create
            <MachineConnectionUpdateRequest>());

        result.Should().BeTrue();
    }

    [Fact]
    public async Task UpdateMachineConnectionStatusShouldReturnFalseWhenMachineConnectionStatusIsNotUpdatedInRepository()
    {
        _machinesRepositoryMock.Setup(x => x.UpdateMachineConnectionStatus(It.IsAny<Guid>(),
            It.IsAny<ConnectionStatus>()))
            .ReturnsAsync(false);

        var result = await _machinesService.UpdateMachineConnectionStatus(_fixture.Create
            <MachineConnectionUpdateRequest>());

        result.Should().BeFalse();
    }

    #endregion
}