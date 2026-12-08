using System.Linq;
using _Content.Data;
using _Content.InGame.Events;
using _Content.InGame.Managers;
using DG.Tweening;
using Opsive.Shared.Events;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Content.InGame.Character.Squads
{
	public class SquadUnit : UnitBase
	{
		[SerializeField] private float _distanceToMaxSpeed = 1f;
		[SerializeField] private Vector2 _speedRange = new Vector2(5f, 7f);
		[SerializeField] private float _speedDuringAttack = 4f;
		public override bool IsDead => _health.IsDead;

		private static readonly int RandomAnimatorParameter = Animator.StringToHash("Random");
		private static readonly int IsMovingAnimatorParam = Animator.StringToHash("IsMoving");
		private static readonly int SkinIdAnimatorParam = Animator.StringToHash("SkinId");
		private UnitSkins _unitSkins;
		private string _currentSkinId;
		private float _stayTime;
		private bool _stayRotated;
		private float _stayTimer;

		protected override void Awake()
		{
			base.Awake();
			_animator?.SetFloat(RandomAnimatorParameter, Random.Range(0f, 1f));
			_unitSkins = GetComponent<UnitSkins>();
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			EventHandler.RegisterEvent(InGameEvents.OnUnitSkinChange, OnUnitSkinChange);
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			EventHandler.UnregisterEvent(InGameEvents.OnUnitSkinChange, OnUnitSkinChange);
		}

		protected override void Update()
		{
			base.Update();
			if (IsDead)
				return;

			if (!_inBattle)
			{
				if (_aiPath.reachedDestination)
				{
					if (!_stayRotated)
					{
						_stayTimer += TimeManager.Instance.DeltaTime;
						if (_stayTimer >= _stayTime)
						{
							transform.DORotate(new Vector3(0f, 180f, 0f), Random.Range(0.5f, 1f));
							_aiPath.enableRotation = false;
							_stayRotated = true;
						}
					}
				}
				else
				{
					_stayTimer = 0f;
					_stayTime = Random.Range(0.3f, 1f);
					_aiPath.enableRotation = true;
					_stayRotated = false;
				}
			}
		}

		private void OnUnitSkinChange()
		{
			var skinId = GetUnitSkinId();
			if (!_currentSkinId.Equals(skinId))
			{
				SetNewSkin(skinId);
			}
		}

		private void SetNewSkin(string skinId)
		{
			_currentSkinId = skinId;
			_unitSkins.SetSkin(skinId);
			var skinAnimatorId = _unitSkins.GetAnimatorSkinId(skinId);
			_animator.SetInteger(SkinIdAnimatorParam, skinAnimatorId);
		}

		private string GetUnitSkinId()
		{
			var levels = PlayerData.Instance.GetSquadLevels(_squad.SquadId);
			var levelInfo = BalanceManager.Instance.WarriorArmorUpgradeInfos
				.FirstOrDefault(w => w.Level == levels.ArmorLevel);
			return levelInfo?.SkinId ?? "1";
		}

		protected override void UpdateAnimator()
		{
			base.UpdateAnimator();
			_animator.SetBool(IsMovingAnimatorParam, _currentSpeed > 0.001f);
		}

		protected override float GetSpeed()
		{
			if (_inBattle)
			{
				return _speedDuringAttack;
			}
			else if (!_aiPath.reachedDestination)
			{
				var distanceT =
					Mathf.Clamp01(Vector3.Distance(_aiPath.destination, transform.position) / _distanceToMaxSpeed);
				var speed = Mathf.Lerp(_speedRange.x, _speedRange.y, distanceT);
				return speed;
			}

			return 0f;
		}

		public override void Initialize(SquadBase squadBase)
		{
			base.Initialize(squadBase);
			_currentSkinId = "0";
			OnUnitSkinChange();
			ShowUnitForMovement(true);
		}

		public override void ShowUnitForMovement(bool force = false)
		{
			base.ShowUnitForMovement(force);
			if (force)
			{
				_rvo.locked = false;
			}
			else
			{
				var delay = Random.Range(0f, 0.35f);
				/*var rotationAngle = transform.eulerAngles;
				rotationAngle.y += 360f;*/
				transform.DOJump(transform.position, 1f, 1, 0.4f)
					.SetDelay(delay)
					.OnComplete(() => _rvo.locked = false);
				/*transform.DORotate(rotationAngle, 0.4f, RotateMode.FastBeyond360)
					.SetDelay(delay)*/
			}

			_rvo.enabled = false;
		}

		public override void ShowUnitForBattle()
		{
			base.ShowUnitForBattle();

			_rvo.enabled = true;
		}
	}
}