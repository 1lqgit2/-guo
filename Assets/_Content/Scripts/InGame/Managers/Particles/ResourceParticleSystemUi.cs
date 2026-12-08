using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Base;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Content.InGame.Managers
{
	public class ResourceParticleSystemUi: Singleton<ResourceParticleSystemUi>
	{
		[Serializable]
		private class ParticleInfo
		{
			public string Id;
			public ParticleUi ResourceParticlePrefab;
		}

		[SerializeField] private RectTransform _parent;
		[SerializeField] private int _particlesCount = 10;
		[SerializeField] private List<ParticleInfo> _particlesInfo;
		private Dictionary<string,List<ParticleUi>> _particlesDic;

		protected override void OnAwake()
		{
			_particlesDic = new Dictionary<string, List<ParticleUi>>();
			foreach (var particleInfo in _particlesInfo)
			{
				var id = particleInfo.Id;
				var particles = new List<ParticleUi>();
				for (int i = 0; i < 20; i++)
				{
					var particle = Instantiate(particleInfo.ResourceParticlePrefab, _parent);
					particle.Initialize(id);
					particle.gameObject.SetActive(false);
					particles.Add(particle);
				}
				_particlesDic.Add(id, particles);
			}
		}
		
		public void StartParticles(string particleId, Vector2 startPoint, Vector2 endPoint)
		{
			var info = _particlesInfo.FirstOrDefault(i => i.Id == particleId);
			if (info == null)
				return;

			if (_particlesDic.TryGetValue(particleId, out var particles))
			{
				StartCoroutine(StartParticleCorutine(startPoint, endPoint, particles));
			}
		}
		
		private IEnumerator StartParticleCorutine(Vector2 startPoint, Vector2 endPoint, List<ParticleUi> particles)
		{
			var availableParticles = particles.Where(p => !p.gameObject.activeSelf).ToList();
			for (int i = 0; i < _particlesCount; i++)
			{
				if (i < availableParticles.Count)
				{
					var coin = availableParticles[i];
					StartParticle(coin, startPoint, endPoint);
					yield return new WaitForSeconds(0.05f);
				}
			}
		}

		private void StartParticle(ParticleUi particleUi, Vector2 startPoint, Vector2 endPosition)
		{
			var rectTr = particleUi.RectTransform;
			rectTr.position = startPoint;
			var coinStartPos = startPoint +
			                   new Vector2(Random.Range(-1f, 1f), Random.Range(0f, 1f)) * (Screen.width / 8f);

			rectTr.gameObject.SetActive(true);
			rectTr.localScale = Vector3.zero;
			var seqBefore = DOTween.Sequence();
			seqBefore.Append(rectTr.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack))
				.Insert(0f, rectTr.DOMove(coinStartPos, 0.2f).SetEase(Ease.InOutCirc))
				.OnComplete(() =>
				{
					var duration = Random.Range(.5f, .8f);
					var seq = DOTween.Sequence();
					seq.Append(rectTr.DOMove(endPosition, duration).SetEase(Ease.InBack))
						.Insert(0f, rectTr.DOScale(new Vector3(0.5f, 0.5f, 0.5f), duration).SetEase(Ease.InOutBack))
						.OnComplete(() => CoinAtTheEndPosition(particleUi));
				});
		}

		private void CoinAtTheEndPosition(ParticleUi coin)
		{
			coin.gameObject.SetActive(false);
		}
	}
}