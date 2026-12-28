using AutoFixture;
using Bogus;
using FluentAssertions;
using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Core.Services;
using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.RepositoryContracts;
using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using Microsoft.Extensions.Logging;
using Moq;

namespace MachinesManagementSystem.ServiceTests;

public class MachineDataValueTypesToCheckServiceTest
{
    private Faker _faker = new();
    private Fixture _fixture = new();
    private Mock<IMachineDataValueTypesToCheckRepository> _machineDataValueTypesToCheckRepositoryMock = new();
    private IMachineDataValueTypesToCheckService _machineDataValueTypesToCheckService;

    public MachineDataValueTypesToCheckServiceTest()
    {
        _machineDataValueTypesToCheckService = new MachineDataValueTypesToCheckService(
            _machineDataValueTypesToCheckRepositoryMock.Object, new Mock<ILogger
            <MachineDataValueTypesToCheckService>>().Object);
    }

    #region AddMachineDataValueTypeToCheck

    [Fact]
    public async Task AddMachineDataValueTypeToCheckShouldReturnMachineDataForValidRequest()
    {
        var request = _fixture.Build<MachineDataValueTypeToCheckAddRequest>()
            .With(x => x.MachineDataValueTypeToCheckName, _faker.Person.FirstName)
            .With(x => x.MinValue, 1)
            .With(x => x.MaxValue, 10)
            .Create();
        _machineDataValueTypesToCheckRepositoryMock.Setup(x => x.AddMachineDataValueTypeToCheck(It.IsAny
            <MachineDataValueTypeToCheck>()))
            .ReturnsAsync(true);

        var result = await _machineDataValueTypesToCheckService.AddMachineDataValueTypeToCheck(request);
        result.Should().NotBeNull();
        result.MachineId.Should().Be(request.MachineId);
        result.MaxValue.Should().Be(request.MaxValue);
        result.MinValue.Should().Be(request.MinValue);
        result.Name.Should().BeEquivalentTo(request.MachineDataValueTypeToCheckName);
    }

    [Fact]
    public async Task AddMachineDataValueTypeToCheckShouldReturnNullForEmptyMachineDataValueTypeToCheckName()
    {
        var request = _fixture.Build<MachineDataValueTypeToCheckAddRequest>()
            .With(x => x.MachineDataValueTypeToCheckName, string.Empty)
            .Create();

        var result = await _machineDataValueTypesToCheckService.AddMachineDataValueTypeToCheck(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task AddMachineDataValueTypeToCheckShouldReturnNullForNullMachineDataValueTypeToCheckName()
    {
        var request = _fixture.Build<MachineDataValueTypeToCheckAddRequest>()
            .With(x => x.MachineDataValueTypeToCheckName, value: null)
            .Create();

        var result = await _machineDataValueTypesToCheckService.AddMachineDataValueTypeToCheck(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task AddMachineDataValueTypeToCheckShouldReturnNullForTooLongMachineDataValueTypeToCheckName()
    {
        var request = _fixture.Build<MachineDataValueTypeToCheckAddRequest>()
            .With(x => x.MachineDataValueTypeToCheckName, value: new string('a', 1001))
            .Create();

        var result = await _machineDataValueTypesToCheckService.AddMachineDataValueTypeToCheck(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task AddMachineDataValueTypeToCheckShouldReturnNullForTooInvalidMinMaxValue()
    {
        var request = _fixture.Build<MachineDataValueTypeToCheckAddRequest>()
            .With(x => x.MachineDataValueTypeToCheckName, _faker.Person.FirstName)
            .With(x => x.MinValue, 10)
            .With(x => x.MaxValue, 1)
            .Create();

        var result = await _machineDataValueTypesToCheckService.AddMachineDataValueTypeToCheck(request);

        result.Should().BeNull();
    }

    [Fact]
    public async Task AddMachineDataValueTypeToCheckShouldReturnNullWhenMachineDataValueTypeToCheckIsNotAddedInRepository()
    {
        var request = _fixture.Build<MachineDataValueTypeToCheckAddRequest>()
            .With(x => x.MachineDataValueTypeToCheckName, _faker.Person.FirstName)
            .With(x => x.MinValue, 1)
            .With(x => x.MaxValue, 10)
            .Create();
        _machineDataValueTypesToCheckRepositoryMock.Setup(x => x.AddMachineDataValueTypeToCheck(It.IsAny
            <MachineDataValueTypeToCheck>()))
            .ReturnsAsync(false);

        var result = await _machineDataValueTypesToCheckService.AddMachineDataValueTypeToCheck(request);

        result.Should().BeNull();
    }

    #endregion
    #region RemoveMachineDataValueTypeToCheck

    [Fact]
    public async Task RemoveMachineDataValueTypeToCheckShouldReturnTrueWhenMachineDataValueTypeToCheckIsRemovedInRepository()
    {
        _machineDataValueTypesToCheckRepositoryMock.Setup(x => x.RemoveMachineDataValueTypeToCheck(
            It.IsAny<Guid>()))
            .ReturnsAsync(true);

        var result = await _machineDataValueTypesToCheckService.RemoveMachineDataValueTypeToCheck
            (_fixture.Create<MachineDataValueTypeToCheckRemoveRequest>());

        result.Should().BeTrue();
    }

    [Fact]
    public async Task RemoveMachineDataValueTypeToCheckShouldReturnFalseWhenMachineDataValueTypeToCheckIsNotRemovedInRepository()
    {
        _machineDataValueTypesToCheckRepositoryMock.Setup(x => x.RemoveMachineDataValueTypeToCheck(
            It.IsAny<Guid>()))
            .ReturnsAsync(false);

        var result = await _machineDataValueTypesToCheckService.RemoveMachineDataValueTypeToCheck
            (_fixture.Create<MachineDataValueTypeToCheckRemoveRequest>());

        result.Should().BeFalse();
    }

    #endregion
}