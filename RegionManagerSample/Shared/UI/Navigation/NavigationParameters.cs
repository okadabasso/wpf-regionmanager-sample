using System;
using System.Collections;
using System.Collections.Generic;

namespace RegionManagerSample.Shared.UI.Navigation;

/// <summary>
/// ナビゲーション時に渡すパラメータを管理するクラス
/// </summary>
public class NavigationParameters : IEnumerable<KeyValuePair<string, object?>>
{
    private readonly Dictionary<string, object?> _parameters = new();

    /// <summary>
    /// パラメータの数
    /// </summary>
    public int Count => _parameters.Count;

    /// <summary>
    /// パラメータをオブジェクトで渡すコンストラクター
    /// </summary>
    public NavigationParameters(object parameters = null!)
    {
        if (parameters is not null)
        {
            foreach (var prop in parameters.GetType().GetProperties())
            {
                var value = prop.GetValue(parameters);
                _parameters[prop.Name] = value;
            }
        }
    }

    /// <summary>
    /// インデクサーでパラメータにアクセス
    /// </summary>
    /// <param name="key">パラメータのキー</param>
    /// <returns>パラメータの値</returns>
    public object? this[string key]
    {
        get => _parameters.TryGetValue(key, out var value) ? value : null;
        set => _parameters[key] = value;
    }

    /// <summary>
    /// パラメータを追加
    /// </summary>
    /// <param name="key">パラメータのキー</param>
    /// <param name="value">パラメータの値</param>
    /// <returns>このインスタンス（メソッドチェーン用）</returns>
    public NavigationParameters Add(string key, object? value)
    {
        _parameters[key] = value;
        return this;
    }

    /// <summary>
    /// 型安全にパラメータを取得
    /// </summary>
    /// <typeparam name="T">期待する型</typeparam>
    /// <param name="key">パラメータのキー</param>
    /// <returns>型変換されたパラメータ値</returns>
    /// <exception cref="InvalidCastException">型変換に失敗した場合</exception>
    public T? GetValue<T>(string key)
    {
        if (!_parameters.TryGetValue(key, out var value))
            return default(T);

        if (value == null)
            return default(T);

        if (value is T typedValue)
            return typedValue;

        // 型変換を試行
        try
        {
            return (T)Convert.ChangeType(value, typeof(T));
        }
        catch (Exception ex)
        {
            throw new InvalidCastException(
                $"パラメータ '{key}' の値 '{value}' を型 '{typeof(T).Name}' に変換できませんでした。", ex);
        }
    }

    /// <summary>
    /// 型安全にパラメータを取得（デフォルト値付き）
    /// </summary>
    /// <typeparam name="T">期待する型</typeparam>
    /// <param name="key">パラメータのキー</param>
    /// <param name="defaultValue">デフォルト値</param>
    /// <returns>型変換されたパラメータ値またはデフォルト値</returns>
    public T GetValueOrDefault<T>(string key, T defaultValue = default!)
    {
        try
        {
            var value = GetValue<T>(key);
            return value ?? defaultValue;
        }
        catch
        {
            return defaultValue;
        }
    }
    public TParameter Get<TParameter>()
    {
        if (typeof(TParameter) == typeof(NavigationParameters))
        {
            return (TParameter)(object)this;
        }
        var parameter = Activator.CreateInstance(typeof(TParameter));
        if (parameter is not null)
        {
            foreach (var property in typeof(TParameter).GetProperties())
            {
                if (_parameters.TryGetValue(property.Name, out var value))
                {
                    try
                    {
                        if (value == null)
                        {
                            property.SetValue(parameter, null);
                        }
                        else if (property.PropertyType.IsAssignableFrom(value.GetType()))
                        {
                            property.SetValue(parameter, value);
                        }
                        else
                        {
                            var convertedValue = Convert.ChangeType(value, property.PropertyType);
                            property.SetValue(parameter, convertedValue);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidCastException(
                            $"プロパティ '{property.Name}' の値 '{value}' を型 '{property.PropertyType.Name}' に変換できませんでした。", ex);
                    }
                }
            }
            return (TParameter)parameter;
        }

        throw new InvalidCastException($"NavigationParameters を型 '{typeof(TParameter).Name}' に変換できません。");
    }

    /// <summary>
    /// 指定されたキーのパラメータが存在するかチェック
    /// </summary>
    /// <param name="key">パラメータのキー</param>
    /// <returns>存在する場合はtrue</returns>
    public bool ContainsKey(string key)
    {
        return _parameters.ContainsKey(key);
    }

    /// <summary>
    /// パラメータを削除
    /// </summary>
    /// <param name="key">削除するパラメータのキー</param>
    /// <returns>削除に成功した場合はtrue</returns>
    public bool Remove(string key)
    {
        return _parameters.Remove(key);
    }

    /// <summary>
    /// すべてのパラメータをクリア
    /// </summary>
    public void Clear()
    {
        _parameters.Clear();
    }

    /// <summary>
    /// すべてのキーを取得
    /// </summary>
    public IEnumerable<string> Keys => _parameters.Keys;

    /// <summary>
    /// すべての値を取得
    /// </summary>
    public IEnumerable<object?> Values => _parameters.Values;

    /// <summary>
    /// 列挙子を取得
    /// </summary>
    /// <returns>KeyValuePairの列挙子</returns>
    public IEnumerator<KeyValuePair<string, object?>> GetEnumerator()
    {
        return _parameters.GetEnumerator();
    }

    /// <summary>
    /// 非ジェネリック列挙子を取得
    /// </summary>
    /// <returns>非ジェネリック列挙子</returns>
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    /// <summary>
    /// パラメータの内容を文字列で表現
    /// </summary>
    /// <returns>パラメータの文字列表現</returns>
    public override string ToString()
    {
        return $"NavigationParameters[{Count}]: {{{string.Join(", ", _parameters.Select(kvp => $"{kvp.Key}={kvp.Value}"))}}}";
    }
}