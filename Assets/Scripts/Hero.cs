using UnityEngine;

public class Hero : MonoBehaviour
{
    [SerializeField] private Wallet wallet;

    public Wallet getWallet()
    {
        return wallet;
    }
}
