using System;
using System.Collections.Generic;
using UnityEngine;

namespace IndieGame.PlayerMechanics
{
    public class PlayerInventory : MonoBehaviour
    {
        [Header("Isi tas karakter")]
        [SerializeField] private List<string> itemList = new List<string>();

        private void Start()
        {
            Ambilbarang("Pedang Besi");
            Ambilbarang("Kunci Gudang");

            Debug.Log($"Jumlah barang di tas sekarang: {itemList.Count}");
        }

        public void Ambilbarang(String nama)
        {
            itemList.Add(nama);
            Debug.Log($"Barang dengan {nama} berhasil dimasukan");
        }

        public void RemoveBarang(String nama)
        {
            if (itemList.Contains(nama))
            {
                itemList.Remove(nama);
                Debug.Log($"{nama} telah dibuang dari tas.");
            } else
            {
                Debug.Log($"Gagal membuang! {nama} tidak ada di dalam tas.");
            }
        }
    }
}
