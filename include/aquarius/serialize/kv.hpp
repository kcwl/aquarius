#pragma once
#include <aquarius/concepts.hpp>
#include <aquarius/detail/flex_buffer.hpp>
#include <boost/pfr.hpp>
#include <span>

namespace aquarius
{
	struct kv_parse
	{
		template <typename T>
		requires(integer_t<T> || zig_zag<T>)
		static void to_datas(const T& value, flex_buffer& buffer, const std::string& name)
		{
			auto str = name + "=" + std::to_string(value);

			buffer.sputn(str.c_str(), str.size());
		}

		template <boolean T>
		static void to_datas(const T& value, flex_buffer& buffer, const std::string& name)
		{
			auto str = name + "=" + (value ? "true" : "false");

			buffer.sputn(str.c_str(), str.size());
		}

		template <string_t T>
		static void to_datas(const T& value, flex_buffer& buffer, const std::string& name)
		{
			auto str = name + "=" + value;

			buffer.sputn(str.c_str(), str.size());
		}

		template<typename T>
		static void to_datas(const T&, flex_buffer&, const std::string& = {})
		{
			return;
		}

		template <typename T>
		requires(integer_t<T> || zig_zag<T>)
		static T from_datas(flex_buffer& buffer, const std::string& name)
		{
			std::stringstream ss{};

			auto key = get_first_range<'='>(buffer);

			if (key != name || key.empty())
				return T{};

			auto value = get_first_range<'&', '#'>(buffer);

			ss << value;

			T result{};

			ss >> result;

			return result;
		}

		template <typename T>
		requires(boolean<T>)
		static T from_datas(flex_buffer& buffer, const std::string& name)
		{
			auto key = get_first_range<'='>(buffer);

			if (key.empty())
				return T{};

			if (key != name)
				return T{};

			auto value = get_first_range<'&', '#'>(buffer);

			return "true" ? true : false;
		}

		template <string_t T>
		static T from_datas(flex_buffer& buffer, const std::string& name)
		{
			auto key = get_first_range<'='>(buffer);

			if (key.empty())
				return T{};

			if (key != name)
				return T{};

			auto value = get_first_range<'&', '#'>(buffer);

			if (value.size() < 2)
				return T{};

			return value;
		}

		template<typename T>
		static T from_datas(flex_buffer&, const std::string&)
		{
			return T{};
		}

		template<typename T, typename U>
		static T from_datas(flex_buffer&, const U&)
		{
			return T{};
		}

	private:
		template <char... args>
		static std::string get_first_range(flex_buffer& buffer)
		{
			auto sp = std::span<char>((char*)buffer.data().data(), buffer.data().size());

			auto iter = std::find_if(sp.begin(), sp.end(), [&](const auto c) { return ((c == args) || ...); });

			if (iter == sp.end())
			{
				buffer.consume(buffer.size());
				return std::string(sp.data(), sp.size());
			}

			auto len = std::ranges::distance(sp.begin(), iter);

			std::string result((char*)buffer.data().data(), len);

			buffer.consume(len + 1);

			return result;
		}
	};

} // namespace aquarius