namespace Trybank.Lib;
public class TrybankLib
{
    public bool Logged;
    public int loggedUser;
    //0 -> Número da conta
    //1 -> Agência
    //2 -> Senha
    //3 -> Saldo
    public int[,] Bank;
    public int registeredAccounts;
    private int maxAccounts = 50;
    public TrybankLib()
    {
        loggedUser = -99;
        registeredAccounts = 0;
        Logged = false;
        Bank = new int[maxAccounts, 4];
    }

    // 1. Construa a funcionalidade de cadastrar novas contas
    public void RegisterAccount(int number, int agency, int pass)
    {   
        if (registeredAccounts >= maxAccounts)
        throw new InvalidOperationException("Limite de contas atingido");

    if (FindAccount(number, agency) != -1)
        throw new ArgumentException("A conta já está sendo usada!");

    Bank[registeredAccounts, 0] = number;
    Bank[registeredAccounts, 1] = agency;
    Bank[registeredAccounts, 2] = pass;
    Bank[registeredAccounts, 3] = 0;
    registeredAccounts++;
}

// Método auxiliar para encontrar uma conta
private int FindAccount(int number, int agency)
{
    for (int index = 0; index < registeredAccounts; index++)
    {
        if (Bank[index, 0] == number && Bank[index, 1] == agency)
            return index;
    }
    return -1;
}

    // 2. Construa a funcionalidade de fazer Login
    public void Login(int number, int agency, int pass)
    {
        if (Logged) throw new AccessViolationException("Usuário já está logado");

    int foundIndex = FindAccount(number, agency);

    if (foundIndex == -1)
        throw new ArgumentException("Agência + Conta não encontrada");

    if (Bank[foundIndex, 2] != pass)
        throw new ArgumentException("Senha incorreta");

    loggedUser = foundIndex;
    Logged = true;
    }

    // 3. Construa a funcionalidade de fazer Logout
    public void Logout()
    {
        if (!Logged) throw new AccessViolationException("Usuário não está logado");
        Logged = false;
        loggedUser = -99;
    }

    // 4. Construa a funcionalidade de checar o saldo
    public int CheckBalance()
    {
        if (!Logged) throw new AccessViolationException("Usuário não está logado");   
        return Bank[loggedUser, 3];
    }

    // 5. Construa a funcionalidade de depositar dinheiro
    public void Deposit(int value)
    {
        if (!Logged) throw new AccessViolationException("Usuário não está logado");
        Bank[loggedUser, 3] = Bank[loggedUser, 3] + value;
    }

    // 6. Construa a funcionalidade de sacar dinheiro
    public void Withdraw(int value)
    {
        if (!Logged)
    throw new AccessViolationException("Usuário não está logado");

if (Bank[loggedUser, 3] < value)
    throw new InvalidOperationException("Saldo insuficiente");

Bank[loggedUser, 3] -= value;
    }

    // 7. Construa a funcionalidade de transferir dinheiro entre contas
    public void Transfer(int destinationNumber, int destinationAgency, int value)
    {
     if (!Logged)
    throw new AccessViolationException("Usuário não está logado");

for (int index = 0; index < registeredAccounts; index++)
{
    if (Bank[index, 0] == destinationNumber && Bank[index, 1] == destinationAgency)
    {
        Bank[index, 3] += value;
        Withdraw(value);
        return;
    }
}

throw new ArgumentException("Conta de destino não encontrada");

    }

}